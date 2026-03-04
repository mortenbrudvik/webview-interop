import type { IpcRequest, IpcResponse, IpcEvent, IpcMessage } from './types';

type PendingRequest = {
  resolve: (data: unknown) => void;
  reject: (error: Error) => void;
  timer: ReturnType<typeof setTimeout>;
};

const pending = new Map<string, PendingRequest>();
const eventListeners = new Map<string, Set<(payload: unknown) => void>>();

let idCounter = 0;

function init() {
  window.chrome.webview.addEventListener('message', (event: MessageEvent<IpcMessage>) => {
    const msg = event.data;

    if (msg.type === 'response') {
      const res = msg as IpcResponse;
      const req = pending.get(res.id);
      if (!req) return;
      pending.delete(res.id);
      clearTimeout(req.timer);

      if (res.success) {
        req.resolve(res.data);
      } else {
        req.reject(new Error(res.error ?? 'Unknown error'));
      }
    } else if (msg.type === 'event') {
      const evt = msg as IpcEvent;
      const listeners = eventListeners.get(evt.event);
      listeners?.forEach((fn) => fn(evt.payload));
    }
  });
}

export function invoke<T>(command: string, payload?: unknown, timeoutMs = 10000): Promise<T> {
  const id = `req-${++idCounter}`;
  const request: IpcRequest = { id, type: 'invoke', command, payload };

  return new Promise<T>((resolve, reject) => {
    const timer = setTimeout(() => {
      pending.delete(id);
      reject(new Error(`Timeout: command '${command}' did not respond within ${timeoutMs}ms`));
    }, timeoutMs);

    pending.set(id, {
      resolve: resolve as (data: unknown) => void,
      reject,
      timer,
    });

    window.chrome.webview.postMessage(request);
  });
}

export function listen(event: string, callback: (payload: unknown) => void): () => void {
  if (!eventListeners.has(event)) {
    eventListeners.set(event, new Set());
  }
  eventListeners.get(event)!.add(callback);

  return () => {
    eventListeners.get(event)?.delete(callback);
  };
}

// Initialize on load
if (typeof window !== 'undefined' && window.chrome?.webview) {
  init();
}
