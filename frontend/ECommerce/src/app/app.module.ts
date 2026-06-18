import { NgModule } from '@angular/core';
import { BrowserModule, provideClientHydration } from '@angular/platform-browser';
import { RouterModule } from '@angular/router';

import { App } from './app';
import { Home } from './home/home';
import { routes } from './app.routes';

@NgModule({
  imports: [BrowserModule, RouterModule.forRoot(routes), App, Home],
  providers: [provideClientHydration()],
  bootstrap: [App],
})
export class AppModule {}
