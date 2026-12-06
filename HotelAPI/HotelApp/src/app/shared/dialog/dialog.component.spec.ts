import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DialogComponent } from './dialog.component';
import { DialogService } from './dialog.service';

describe('DialogComponent', () => {
  let fixture: ComponentFixture<DialogComponent>;
  let dialog: DialogService;
  let host: HTMLElement;

  const flush = async () => {
    fixture.detectChanges();
    await fixture.whenStable();
    await Promise.resolve();
    fixture.detectChanges();
  };
  const buttons = () => Array.from(host.querySelectorAll<HTMLButtonElement>('.dialog-actions button'));
  const press = (key: string) => document.dispatchEvent(new KeyboardEvent('keydown', { key }));

  beforeEach(async () => {
    await TestBed.configureTestingModule({ imports: [DialogComponent] }).compileComponents();
    fixture = TestBed.createComponent(DialogComponent);
    dialog = TestBed.inject(DialogService);
    host = fixture.nativeElement;
    document.body.appendChild(host);
    fixture.detectChanges();
  });

  afterEach(() => host.remove());

  it('renders nothing until a dialog is requested', () => {
    expect(host.querySelector('[role="alertdialog"]')).toBeNull();
  });

  it('shows the title, message and both buttons for a confirmation', async () => {
    dialog.confirm({ title: 'Delete room 101?', message: 'This cannot be undone.' });
    await flush();
    expect(host.querySelector('#app-dialog-title')?.textContent).toContain('Delete room 101?');
    expect(host.querySelector('#app-dialog-message')?.textContent).toContain('This cannot be undone.');
    expect(buttons().map(b => b.textContent?.trim())).toEqual(['Cancel', 'Delete']);
    expect(document.body.classList).toContain('dialog-open');
  });

  it('resolves true when the confirm button is clicked and closes', async () => {
    const result = dialog.confirm({ title: 't', message: 'm' });
    await flush();
    buttons()[1].click();
    expect(await result).toBeTrue();
    await flush();
    expect(host.querySelector('[role="alertdialog"]')).toBeNull();
    expect(document.body.classList).not.toContain('dialog-open');
  });

  it('resolves false on Cancel, Escape and backdrop click', async () => {
    let result = dialog.confirm({ title: 't', message: 'm' });
    await flush();
    buttons()[0].click();
    expect(await result).toBeFalse();

    result = dialog.confirm({ title: 't', message: 'm' });
    await flush();
    press('Escape');
    expect(await result).toBeFalse();

    result = dialog.confirm({ title: 't', message: 'm' });
    await flush();
    host.querySelector<HTMLElement>('.dialog-backdrop')!.click();
    expect(await result).toBeFalse();
  });

  it('focuses Cancel for destructive confirmations so Enter does not delete', async () => {
    dialog.confirm({ title: 't', message: 'm', tone: 'danger' });
    await flush();
    expect(document.activeElement).toBe(buttons()[0]);
  });

  it('shows a single OK button for notifications', async () => {
    const result = dialog.notify({ title: 'Booking updated', message: 'Saved.', tone: 'success' });
    await flush();
    expect(buttons().map(b => b.textContent?.trim())).toEqual(['OK']);
    expect(host.querySelector('.dialog-icon')?.getAttribute('data-tone')).toBe('success');
    buttons()[0].click();
    await expectAsync(result).toBeResolved();
  });

  it('cancels an older dialog when a new one opens', async () => {
    const first = dialog.confirm({ title: 'first', message: 'm' });
    dialog.confirm({ title: 'second', message: 'm' });
    expect(await first).toBeFalse();
    await flush();
    expect(host.querySelector('#app-dialog-title')?.textContent).toContain('second');
  });
});
