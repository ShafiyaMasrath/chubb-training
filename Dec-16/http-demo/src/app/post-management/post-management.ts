import { Component, inject, signal } from '@angular/core';
import { Post, Posts } from '../post';

@Component({
  imports: [],
  selector: 'app-post-management',
  styleUrls: ['./post-management.css'],
  templateUrl: './post-management.html',
})
export class PostManagement {
  post = inject(Post);
  posts=signal<Posts[]>([]);
  message=signal('');
  loadPosts(){
    this.post.getPosts().subscribe({
      next:value=>{
        this.posts.set(value);
        this.message.set('Posts loaded successfully');
      },
      error:err=>{
        this.message.set('Failed to load posts');
      }
    });
  }
  //get users by id
  getPostById(id:number){
    this.post.getPostById(id).subscribe({
      next:data=>{
        console.log(data);
        this.message.set('Post loaded successfully');
      },
      error:err=>{
        this.message.set('failed to load post by id')
      }
    });
  }
  //add post
  addPost(){
    let newPost={
      title:'New Post',
      body:'This is a new post',
      userId: 1
    };
    this.post.addPost(newPost).subscribe({
      next:data=>{
        console.log(data);
        this.message.set('Post added successfully');
      },
      error:err=>{
        this.message.set('Failed to add post');
      }
    });
  }
  //delete post
  
   updatePost(post: Posts) {
  
      let updatedPost = {
        ...post,
        title: 'Updated Post'
      };
  
      this.post.updatePost(
        post.id, updatedPost
      ).subscribe({
  
        next: data => {
  
          console.log('Updated:', data);
  
          this.posts.update(oldPosts =>
            oldPosts.map(p => p.id === post.id ? data : p)
          );
  
          this.message.set('Post updated successfully');
  
        },
  
        error: err => console.log(err)
  
      });
  
    }
  
    // PATCH
  
    updatePostTitle(id: number) {
      const post = this.posts().find(item => item.id === id);
      if (!post) {
        this.message.set('Post not found');
        return;
      }

      this.post.updatePost(id, {
        ...post,
        title: 'Updated Title'
      }).subscribe({
  
        next: data => {
  
          console.log('Patched:', data);
  
          this.posts.update(oldPosts =>
            oldPosts.map(p => p.id === id ? data : p)
          );
  
          this.message.set('Post title  updated successfully');
  
        },
  
        error: err => console.log(err)
  
      });
  
    }
  
    // DELETE
  
    deletePostById(id: number) {
  
      this.post.deletePost(id).subscribe({
  
        next: (data: unknown) => {
  
          console.log('Deleted:', data);
  
          this.posts.update(oldPosts =>
            oldPosts.filter(p => p.id !== id)
          );
  
          this.message.set('Post deleted successfully');
  
        },
  
        error: err => console.log(err)
  
      });
  
    }
}