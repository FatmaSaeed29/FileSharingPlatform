import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LoginComponent } from './auth/login/login.component';
import { RegisterComponent } from './auth/register/register.component';
import { HomeComponent } from './home/home.component';
import { FoldersComponent } from './folders/folders.component';
import { FilesComponent } from './files/files.component';
import { UploadComponent } from './upload/upload.component';
import { PublicShareComponent } from './public-share/public-share.component';
import { NotFoundComponent } from './not-found/not-found.component';

const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'folders', component: FoldersComponent },
  { path: 'folders/:id', component: FilesComponent },
  { path: 'upload/:folderId', component: UploadComponent },
  { path: 'share/:fileId', component: PublicShareComponent },
  { path: '**', component: NotFoundComponent }

];


@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { 
  
}


