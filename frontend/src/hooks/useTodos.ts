import { useState, useEffect, useCallback } from 'react';
import type { TodoItem } from '../features/todos/types';
import { todoApi } from '../features/todos/todoApi';

export function useTodos() {
  const [todos, setTodos] = useState<TodoItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const load = useCallback(async () => {
    try {
      setError(null);
      const items = await todoApi.getAll();
      setTodos(items);
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Failed to load todos');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    load();
  }, [load]);

  const add = async (title: string) => {
    const item = await todoApi.add(title);
    setTodos((prev) => [...prev, item]);
  };

  const toggle = async (todo: TodoItem) => {
    const updated = await todoApi.update({ ...todo, completed: !todo.completed });
    setTodos((prev) => prev.map((t) => (t.id === updated.id ? updated : t)));
  };

  const remove = async (id: string) => {
    await todoApi.delete(id);
    setTodos((prev) => prev.filter((t) => t.id !== id));
  };

  return { todos, loading, error, add, toggle, remove };
}
