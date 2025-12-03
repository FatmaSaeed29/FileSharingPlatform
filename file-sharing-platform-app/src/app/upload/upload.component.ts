import { Component } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FileService } from '../services/file.service';

@Component({
  selector: 'app-upload',
  templateUrl: './upload.component.html'
})
export class UploadComponent {
  folderId: any;
  selectedFile: any;

  constructor(
    private route: ActivatedRoute,
    private fileService: FileService,
    private router: Router
  ) {
    this.folderId = this.route.snapshot.paramMap.get('folderId');
  }

  onFileSelected(event: any) {
    this.selectedFile = event.target.files[0];
  }

  upload() {
    if (!this.selectedFile) {
      alert('Please select a file first');
      return;
    }

    this.fileService.uploadFile(this.selectedFile, this.folderId).subscribe({
      next: (res) => {
        alert('File uploaded successfully');
        this.router.navigate(['/folders', this.folderId]);
      },
      error: (err) => console.error(err)
    });
  }
}
