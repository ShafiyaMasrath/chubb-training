
import { TestBed } from '@angular/core/testing';
import { Library } from './library';

describe('Library', () => {
  let service: Library;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Library);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should check initial book count', () => {
    expect(service.getAvailableBooks()).toBe(50);
  });

  it('should add 10 books', () => {
    service.addBooks(10);
    expect(service.getAvailableBooks()).toBe(60);
  });

  it('should borrow 5 books', () => {
    service.borrowBooks(5);
    expect(service.getAvailableBooks()).toBe(45);
  });

  it('should reject borrowing 60 books', () => {
    expect(() => service.borrowBooks(60))
      .toThrowError();

    expect(service.getAvailableBooks()).toBe(50);
  });

  it('should borrow 10 and return 5 books', () => {
    service.borrowBooks(10);
    service.returnBooks(5);

    expect(service.getAvailableBooks()).toBe(45);
  });

  it('should check availability of 20 books', () => {
    expect(service.isAvailable(20)).toBe(true);
  });

  it('should check availability of 100 books', () => {
    expect(service.isAvailable(100)).toBe(false);
  });

  it('should reject negative quantity', () => {
    expect(() => service.addBooks(-10)).toThrowError();

    expect(service.getAvailableBooks()).toBe(50);
  });
});
