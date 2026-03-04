import { invoke } from '../../bridge/ipc';
import type { TodoItem } from './types';

export const todoApi = {
  getAll: () => invoke<TodoItem[]>('get_todos'),

  add: (title: string) => invoke<TodoItem>('add_todo', { title }),

  update: (item: TodoItem) =>
    invoke<TodoItem>('update_todo', {
      id: item.id,
      title: item.title,
      completed: item.completed,
    }),

  delete: (id: string) => invoke<boolean>('delete_todo', { id }),
};
