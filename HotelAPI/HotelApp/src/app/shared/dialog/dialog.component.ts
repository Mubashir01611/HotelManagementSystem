import { Component, effect, ElementRef, HostListener, viewChild } from '@angular/core';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import {
  faCircleCheck, faCircleExclamation, faCircleInfo, faCircleQuestion, faTriangleExclamation, IconDefinition
} from '@fortawesome/free-solid-svg-icons';
import { DialogService, DialogTone } from './dialog.service';

const icons: Record<DialogTone, IconDefinition> = {
  danger: faTriangleExclamation,
  primary: faCircleQuestion,
  success: faCircleCheck,
  error: faCircleExclamation,
  info: faCircleInfo,
};

@Component({
  selector: 'app-dialog',
  imports: [FontAwesomeModule],
  templateUrl: './dialog.component.html',
  styleUrl: './dialog.component.css'
})
export class DialogComponent {
  private cancelButton = viewChild<ElementRef<HTMLButtonElement>>('cancelButton');
  private confirmButton = viewChild<ElementRef<HTMLButtonElement>>('confirmButton');
  private returnFocusTo: HTMLElement | null = null;

  constructor(public dialog: DialogService) {
    effect(() => {
      const request = this.dialog.current();
      if (request) {
        this.returnFocusTo ??= document.activeElement as HTMLElement | null;
        document.body.classList.add('dialog-open');
        // Destructive confirmations focus Cancel so a stray Enter never deletes anything.
        queueMicrotask(() => {
          const target = request.kind === 'confirm' && request.tone === 'danger' ? this.cancelButton() : this.confirmButton();
          target?.nativeElement.focus();
        });
      } else {
        document.body.classList.remove('dialog-open');
        this.returnFocusTo?.focus?.();
        this.returnFocusTo = null;
      }
    });
  }

  iconFor(tone: DialogTone) {
    return icons[tone];
  }

  @HostListener('document:keydown.escape')
  onEscape() {
    if (this.dialog.current()) this.dialog.close(false);
  }

  // Keep Tab inside the dialog while it is open.
  @HostListener('document:keydown.tab', ['$event'])
  onTab(event: Event) {
    if (!this.dialog.current()) return;
    const buttons = [this.cancelButton()?.nativeElement, this.confirmButton()?.nativeElement].filter(Boolean) as HTMLElement[];
    if (buttons.length < 2) {
      event.preventDefault();
      buttons[0]?.focus();
      return;
    }
    const keyboard = event as KeyboardEvent;
    const index = buttons.indexOf(document.activeElement as HTMLElement);
    const next = keyboard.shiftKey ? (index <= 0 ? buttons.length - 1 : index - 1) : (index + 1) % buttons.length;
    event.preventDefault();
    buttons[next].focus();
  }
}
