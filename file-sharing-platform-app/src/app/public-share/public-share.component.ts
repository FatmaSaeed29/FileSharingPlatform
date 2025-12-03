import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { PublicShareLinkService } from '../services/share.service';

@Component({
  selector: 'app-public-share',
  templateUrl: './public-share.component.html'
})
export class PublicShareComponent implements OnInit {
  fileId: any;
  shareLink: string = "";

  constructor(
    private route: ActivatedRoute,
    private shareService: PublicShareLinkService
  ) {
    this.fileId = this.route.snapshot.paramMap.get('fileId');
  }

  ngOnInit() {
    this.createShareLink();
  }

  createShareLink() {
    this.shareService.createFileShare(this.fileId).subscribe({
      next: (res: any) => this.shareLink = res.url,
      error: (err) => console.error(err)
    });
  }

  copyLink() {
    navigator.clipboard.writeText(this.shareLink)
      .then(() => alert('Link copied!'))
      .catch(err => alert('Failed to copy link'));
  }
}
