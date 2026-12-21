import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Product } from './product';
import { Discount } from '../discount';

describe('Product', () => {

  let component: Product;
  let fixture: ComponentFixture<Product>;

  let mockDiscountService: Discount;

  beforeEach(async () => {

    mockDiscountService = {
      getDiscountPercentage: () => 10
    } as Discount;

    await TestBed.configureTestingModule({

      imports: [Product],

      providers: [
        {
          provide: Discount,
          useValue: mockDiscountService
        }
      ]

    }).compileComponents();

    fixture = TestBed.createComponent(Product);

    component = fixture.componentInstance;

    fixture.detectChanges();

  });

  it('should create the component', () => {

    expect(component).toBeTruthy();

  });

  it('should calculate 10% discount', () => {

    mockDiscountService.getDiscountPercentage = () => 10;

    component.calculateFinalPrice();

    expect(component.finalPrice).toBe(1800);

  });

  it('should calculate 25% discount', () => {

    mockDiscountService.getDiscountPercentage = () => 25;

    component.calculateFinalPrice();

    expect(component.finalPrice).toBe(1500);

  });

  it('should calculate 0% discount', () => {

    mockDiscountService.getDiscountPercentage = () => 0;

    component.calculateFinalPrice();

    expect(component.finalPrice).toBe(2000);

  });

  it('should calculate 50% discount', () => {

    mockDiscountService.getDiscountPercentage = () => 50;

    component.calculateFinalPrice();

    expect(component.finalPrice).toBe(1000);

  });

  it('should calculate 100% discount', () => {

    mockDiscountService.getDiscountPercentage = () => 100;

    component.calculateFinalPrice();

    expect(component.finalPrice).toBe(0);

  });

  it('should display final price after clicking button', () => {

    mockDiscountService.getDiscountPercentage = () => 10;

    const button: HTMLButtonElement =
      fixture.nativeElement.querySelector('button');

    button.click();

    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('1800');

  });

});