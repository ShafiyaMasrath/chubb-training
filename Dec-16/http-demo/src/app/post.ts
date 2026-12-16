import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

export interface Posts {
  id: number;
  title: string;
  body: string;
  userId: number;
}

@Injectable({ providedIn: 'root' })
export class Post {
    private http=inject(HttpClient);
    private apiUrl='https://jsonplaceholder.typicode.com/posts';
    getPosts(){
      return this.http.get<Posts[]>(this.apiUrl);
    }
    getPostById(id:number){
      return this.http.get<Posts>(`${this.apiUrl}/${id}`);
    }
    addPost(post: Omit<Posts, 'id'>){
      return this.http.post<Posts>(this.apiUrl, post);

    }
    updatePost(id:number,post:Posts){
      return this.http.put<Posts>(`${this.apiUrl}/${id}`, post);
    }
    deletePost(id:number){
      return this.http.delete(`${this.apiUrl}/${id}`);
    }
    patchPost(id: number, post: Partial<Posts>) {
        return this.http.patch<Posts>(
          `${this.apiUrl}/${id}`, post
        );
      }
}

