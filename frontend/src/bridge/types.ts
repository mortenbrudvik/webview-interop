export interface IpcRequest {
  id: string;
  type: 'invoke';
  command: string;
  payload?: unknown;
}

export interface IpcResponse {
  id: string;
  type: 'response';
  success: boolean;
  data?: unknown;
  error?: string;
}

export interface IpcEvent {
  type: 'event';
  event: string;
  payload?: unknown;
}

export type IpcMessage = IpcResponse | IpcEvent;

declare global {
  interface Window {
    chrome: {
      webview: {
        postMessage(message: unknown): void;
        addEventListener(type: 'message', listener: (event: MessageEvent<IpcMessage>) => void): void;
        removeEventListener(type: 'message', listener: (event: MessageEvent<IpcMessage>) => void): void;
      };
    };
  }
}
