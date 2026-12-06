import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { AdminService, AdminUser } from '../../_service/admin.service';
import { AuthServiceService } from '../../_service/auth-service.service';
import { DialogService } from '../../../shared/dialog/dialog.service';
import { UsersComponent } from './users.component';

const user = (id: number, fullName: string, extra: Partial<AdminUser> = {}): AdminUser => ({
  id, fullName, email: `${fullName}@example.com`, role: 2, phoneNumber: '1',
  createdAt: `2026-01-${String(10 + id).padStart(2, '0')}`, isDeleted: false, deletedAt: null, ...extra,
});

describe('UsersComponent bulk delete', () => {
  let fixture: ComponentFixture<UsersComponent>;
  let component: UsersComponent;
  let admin: jasmine.SpyObj<AdminService>;
  let dialog: jasmine.SpyObj<DialogService>;
  const ME = 1;

  const rows = () => Array.from<HTMLTableRowElement>(fixture.nativeElement.querySelectorAll('tbody tr'));
  const headerBox = () => fixture.nativeElement.querySelector('thead input[type=checkbox]') as HTMLInputElement;

  beforeEach(async () => {
    admin = jasmine.createSpyObj<AdminService>('AdminService', ['getUsers', 'deleteUsers', 'deleteUser', 'restoreUser']);
    admin.getUsers.and.returnValue(of([
      user(ME, 'me admin', { role: 0 }),
      user(2, 'alice'),
      user(3, 'bob'),
      user(4, 'carol'),
    ]));
    admin.deleteUsers.and.returnValue(of({ deleted: 2 }));
    dialog = jasmine.createSpyObj<DialogService>('DialogService', ['confirm', 'notify']);
    dialog.notify.and.resolveTo();

    await TestBed.configureTestingModule({
      imports: [UsersComponent],
      providers: [
        { provide: AdminService, useValue: admin },
        { provide: DialogService, useValue: dialog },
        { provide: AuthServiceService, useValue: { getUserPayload: () => ({ nameid: String(ME) }) } },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(UsersComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('offers no checkbox on your own row', () => {
    const mine = rows().find(r => r.textContent!.includes('me admin'))!;
    expect(mine.querySelector('input[type=checkbox]')).toBeNull();
    expect(rows().filter(r => r.querySelector('input[type=checkbox]')).length).toBe(3);
  });

  it('select-all selects every visible user except yourself', () => {
    headerBox().click();
    fixture.detectChanges();
    expect([...component.selected].sort()).toEqual([2, 3, 4]);
    expect(fixture.nativeElement.textContent).toContain('3 selected');
  });

  it('select-all respects the search box', () => {
    component.search = 'ali';
    fixture.detectChanges();
    headerBox().click();
    expect([...component.selected]).toEqual([2]);
  });

  it('header checkbox is indeterminate when only some are selected', () => {
    component.toggle(user(2, 'alice'), true);
    fixture.detectChanges();
    expect(headerBox().indeterminate).toBeTrue();
    expect(headerBox().checked).toBeFalse();
  });

  it('does nothing when the confirmation is cancelled', async () => {
    dialog.confirm.and.resolveTo(false);
    component.toggle(user(2, 'alice'), true);
    await component.deleteSelected();
    expect(admin.deleteUsers).not.toHaveBeenCalled();
    expect(component.selected.size).toBe(1);
  });

  it('confirms once, then deletes the selected ids in one call', async () => {
    dialog.confirm.and.resolveTo(true);
    component.toggle(user(2, 'alice'), true);
    component.toggle(user(4, 'carol'), true);
    await component.deleteSelected();

    expect(dialog.confirm).toHaveBeenCalledTimes(1);
    const options = dialog.confirm.calls.mostRecent().args[0];
    expect(options.title).toBe('Delete 2 users?');
    expect(options.message).toContain('alice');
    expect(options.message).toContain('carol');
    expect(admin.deleteUsers).toHaveBeenCalledTimes(1);
    expect([...admin.deleteUsers.calls.mostRecent().args[0]].sort()).toEqual([2, 4]);
    expect(dialog.notify).toHaveBeenCalled();
    expect(component.selected.size).toBe(0);
  });

  it('never offers deleted users for selection', () => {
    expect(component.canSelect(user(9, 'gone', { isDeleted: true }))).toBeFalse();
  });
});
