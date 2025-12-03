import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PublicShareLinkService {
  private baseUrl = 'http://localhost:5056/api/links';

  constructor(private http: HttpClient) { }

  createFileShare(fileId: string, password?: string, expireDays?: number): Observable<any> {
    return this.http.post(`${this.baseUrl}/file/${fileId}`, { password, expireDays });
  }

  createFolderShare(folderId: string, password?: string, expireDays?: number): Observable<any> {
    return this.http.post(`${this.baseUrl}/folder/${folderId}`, { password, expireDays });
  }

  disableLink(linkId: string): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${linkId}`);
  }

  getLink(token: string): Observable<any> {
    return this.http.get(`${this.baseUrl}/${token}`);
  }
}
