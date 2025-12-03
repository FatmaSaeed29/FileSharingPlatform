import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class FileService {
  private baseUrl = 'http://localhost:5056/api/files';

  constructor(private http: HttpClient) { }

  getFiles(folderId: string): Observable<any> {
    return this.http.get(`${this.baseUrl}/folder/${folderId}/items`);
  }

  uploadFile(file: File, folderId: string): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);
    formData.append('folderId', folderId);

    return this.http.post(`${this.baseUrl}/upload`, formData);
  }
}
