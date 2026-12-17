import { NgModule, provideBrowserGlobalErrorListeners } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { Home } from './home/home';
import { Policies } from './policies/policies';
import { PolicyDetails } from './policy-details/policy-details';
import { About } from './about/about';
import { PageNotFound } from './page-not-found/page-not-found';
import { CommonModule } from '@angular/common';
@NgModule({
  declarations: [App, Home, Policies, PolicyDetails, About, PageNotFound],
  imports: [BrowserModule, AppRoutingModule, CommonModule],
  providers: [provideBrowserGlobalErrorListeners()],
  bootstrap: [App],
})
export class AppModule {}
