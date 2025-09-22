import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiServiceProxy, TodoItem } from '../../client';

@Component({
  selector: 'app-todos',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './todos.component.html',
  styleUrl: './todos.component.css'
})
export class TodosComponent implements OnInit {
  todos: TodoItem[] = [];
  selectedTodo: TodoItem | null = null; // used for both create & edit
  constructor(private api: ApiServiceProxy) { }
  ngOnInit(): void { this.loadTodos(); }

  loadTodos() {
    this.selectedTodo = null;
    this.api.todosGet().subscribe({
      next: (data) => this.todos = data,
      error: (err) => console.error('Error loading todos:', err)
    });
  }

  createNew() {
    this.selectedTodo = new TodoItem({ name: '' });
  }

  edit(todo: TodoItem) {
    this.selectedTodo = todo;
  }

  save() {
    if (!this.selectedTodo) return;
    if (this.selectedTodo.id && this.selectedTodo.id > 0) {
      this.api.todosPut(this.selectedTodo)
        .subscribe(
          {
            next: () => { this.loadTodos(); },
            error: (err) => { console.error('Error loading todos:', err) },
          }
        );
    } else {
      this.api.todosPost(this.selectedTodo)
        .subscribe(
          {
            next: () => { this.loadTodos(); },
            error: (err) => { console.error('Error loading todos:', err); this.loadTodos(); }
          }
        );
    }
  }

  cancel() {
    this.selectedTodo = null;
  }

  toggleComplete(todo: TodoItem) {
    todo.completedAt = todo.completedAt ? undefined : new Date();
    this.api.todosPut(todo)
      .subscribe(
        {
          next: () => { this.loadTodos(); },
          error: (err) => { console.error('Error loading todos:', err) },
        });
  }

  delete(todo: TodoItem) {
    this.api.todosDelete(todo)
      .subscribe(
        {
          next: () => { this.loadTodos(); },
          error: (err) => { console.error('Error loading todos:', err) },
        });
  }
}
