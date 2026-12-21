import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Tmeperature } from './tmeperature';

describe('Tmeperature', () => {
  let component: Tmeperature;
  let fixture: ComponentFixture<Tmeperature>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Tmeperature],
    }).compileComponents();

    fixture = TestBed.createComponent(Tmeperature);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  
  it('should have an initial temperature of 24', () => {
    expect(component.temperature).toBe(24);
  });
  it('should increase the temperature by 1', () => {
    component.increaseTemperature(component.temperature);
    expect(component.temperature).toBe(25);
  });
  it('should decrease the temperature by 1', () => {
    component.decreaseTemperature(component.temperature);
    expect(component.temperature).toBe(23);
  });
  it('should reset the temperature to 24', () => {
    component.resetTemperature();
    expect(component.temperature).toBe(24);
  });
  it('should increae the temperature twice and then reset it', () => {
    component.increaseTemperature(component.temperature);
    component.increaseTemperature(component.temperature);
    expect(component.temperature).toBe(26);
    component.resetTemperature();
    expect(component.temperature).toBe(24);
  });
  it('should increae the temperature when it is 30', () => {
    component.temperature = 30;
    component.increaseTemperature(component.temperature);
    expect(component.temperature).toBe(30);
  });
  it('should not decrease the temperature below 16', () => {
    component.temperature = 16;
    component.decreaseTemperature(component.temperature);
    expect(component.temperature).toBe(16);
  });
});
