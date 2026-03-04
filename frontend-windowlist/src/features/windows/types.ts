export interface WindowInfo {
  handle: string;
  title: string;
  className: string;
  processName: string;
  processId: number;
  isVisible: boolean;
}

export interface WindowsChangedEvent {
  windows: WindowInfo[];
  added: WindowInfo[];
  removed: WindowInfo[];
}
