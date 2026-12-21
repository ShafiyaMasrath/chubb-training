import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-tmeperature',
  styleUrl: './tmeperature.css',
  templateUrl: './tmeperature.html',
})
export class Tmeperature {
  temperature = 24;
  increaseTemperature(temperature: number) {
    if(temperature <30){
      this.temperature = temperature + 1;
    }
  }
  decreaseTemperature(temperature: number) {
    if(temperature >16&&temperature <=30){
      this.temperature = temperature - 1;
    }
  }
  resetTemperature() {
    this.temperature = 24;
  }
}
