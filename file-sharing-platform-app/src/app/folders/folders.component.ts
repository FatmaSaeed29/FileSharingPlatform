import { Component, OnInit } from '@angular/core';
import { FolderService } from '../services/folder.service';

@Component({
  selector: 'app-folders',
  templateUrl: './folders.component.html'
})
export class FoldersComponent implements OnInit {
  folders: any[] = [];

  constructor(private folderService: FolderService) {}

  ngOnInit() {
    this.loadFolders();
  }

  loadFolders() {
    this.folderService.getFolders().subscribe({
      next: (res: any) => this.folders = res,
      error: (err) => console.error(err)
    });
  }
}
