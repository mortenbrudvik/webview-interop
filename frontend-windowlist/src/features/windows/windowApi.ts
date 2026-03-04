import { invoke, listen } from '../../bridge/ipc';
import type { WindowInfo, WindowsChangedEvent } from './types';

export const windowApi = {
  getAll: () => invoke<WindowInfo[]>('get_windows'),

  onWindowsChanged: (callback: (event: WindowsChangedEvent) => void): (() => void) => {
    return listen('windows_changed', (payload) => {
      callback(payload as WindowsChangedEvent);
    });
  },
};
