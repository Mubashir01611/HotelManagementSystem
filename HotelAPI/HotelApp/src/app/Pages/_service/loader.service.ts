import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
// loader.service.ts
@Injectable({ providedIn: 'root' })
export class LoaderService {
  private loading = new BehaviorSubject<boolean>(false);
  loading$ = this.loading.asObservable();

  show() { this.loading.next(true); }
  hide() { this.loading.next(false); }
}
