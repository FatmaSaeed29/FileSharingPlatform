import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { FileService } from '../services/file.service';

@Component({
  selector: 'app-files',
  templateUrl: './files.component.html'
})
export class FilesComponent implements OnInit {
  folderId: any;
  files: any[] = [];

  constructor(private route: ActivatedRoute, private fileService: FileService) {
    this.folderId = this.route.snapshot.paramMap.get('id');
  }

  ngOnInit() {
    this.loadFiles();
  }

  loadFiles() {
    this.fileService.getFiles(this.folderId).subscribe({
      next: (res: any) => this.files = res.items,
      error: (err) => console.error(err)
    });
  }
}
