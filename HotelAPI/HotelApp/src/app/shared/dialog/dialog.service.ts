import { Injectable, signal } from '@angular/core';

export type DialogTone = 'danger' | 'primary' | 'success' | 'error' | 'info';

export interface DialogRequest {
  kind: 'confirm' | 'notify';
  title: string;
  message: string;
  tone: DialogTone;
  confirmText: string;
  cancelText: string;
  resolve: (confirmed: boolean) => void;
}

export interface ConfirmOptions {
  title: string;
  message: string;
  confirmText?: string;
  cancelText?: string;
  tone?: 'danger' | 'primary';
}

export interface NotifyOptions {
  title: string;
  message: string;
  okText?: string;
  tone?: 'success' | 'error' | 'info';
}

@Injectable({ providedIn: 'root' })
export class DialogService {
  readonly current = signal<DialogRequest | null>(null);

  confirm(options: ConfirmOptions): Promise<boolean> {
    return this.open({
      kind: 'confirm',
      title: options.title,
      message: options.message,
      tone: options.tone ?? 'danger',
      confirmText: options.confirmText ?? 'Delete',
      cancelText: options.cancelText ?? 'Cancel',
    });
  }

  notify(options: NotifyOptions): Promise<void> {
    return this.open({
      kind: 'notify',
      title: options.title,
      message: options.message,
      tone: options.tone ?? 'info',
      confirmText: options.okText ?? 'OK',
      cancelText: '',
    }).then(() => undefined);
  }

  close(confirmed: boolean) {
    const request = this.current();
    if (!request) return;
    this.current.set(null);
    request.resolve(confirmed);
  }

  private open(request: Omit<DialogRequest, 'resolve'>): Promise<boolean> {
    // Only one dialog is shown at a time; a newer request dismisses the older one as "cancelled".
    this.close(false);
    return new Promise<boolean>(resolve => this.current.set({ ...request, resolve }));
  }
}
