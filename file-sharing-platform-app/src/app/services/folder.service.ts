import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class FolderService {
  private baseUrl = 'http://localhost:5056/api/folders';

  constructor(private http: HttpClient) { }

  getFolders(): Observable<any> {
    return this.http.get(this.baseUrl);
  }

  getFolderById(id: string): Observable<any> {
    return this.http.get(`${this.baseUrl}/${id}`);
  }

  createFolder(data: { name: string, parentFolderId?: string }): Observable<any> {
    return this.http.post(this.baseUrl, data);
  }
}
