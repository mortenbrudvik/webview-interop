import { useState, useEffect, useCallback, useRef } from 'react';
import type { WindowInfo } from '../features/windows/types';
import { windowApi } from '../features/windows/windowApi';

export function useWindows() {
  const [windows, setWindows] = useState<WindowInfo[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [recentlyAdded, setRecentlyAdded] = useState<Set<string>>(new Set());
  const [isLive, setIsLive] = useState(false);
  const timersRef = useRef<Map<string, ReturnType<typeof setTimeout>>>(new Map());

  const refresh = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const result = await windowApi.getAll();
      setWindows(result);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to fetch windows');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    refresh();
  }, [refresh]);

  useEffect(() => {
    const unsubscribe = windowApi.onWindowsChanged((event) => {
      setWindows(event.windows);
      setIsLive(true);

      if (event.added.length > 0) {
        const addedHandles = event.added.map((w) => w.handle);
        setRecentlyAdded((prev) => {
          const next = new Set(prev);
          addedHandles.forEach((h) => next.add(h));
          return next;
        });

        // Clear highlights after 2s
        addedHandles.forEach((handle) => {
          // Clear any existing timer for this handle
          const existing = timersRef.current.get(handle);
          if (existing) clearTimeout(existing);

          const timer = setTimeout(() => {
            setRecentlyAdded((prev) => {
              const next = new Set(prev);
              next.delete(handle);
              return next;
            });
            timersRef.current.delete(handle);
          }, 2000);
          timersRef.current.set(handle, timer);
        });
      }
    });

    return () => {
      unsubscribe();
      timersRef.current.forEach((timer) => clearTimeout(timer));
      timersRef.current.clear();
    };
  }, []);

  return { windows, loading, error, refresh, recentlyAdded, isLive };
}
