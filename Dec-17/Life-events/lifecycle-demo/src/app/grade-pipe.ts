import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'grade',
})
export class GradePipe implements PipeTransform {
  transform(value:number): string {
    if(90<value&&value<=90){
      return 'Excellent'
    }
    else if(75<value&&value<=89){
      return 'Very Good'
    }
    else if(60<value&&value<=74){
      return 'Good'
    }
    else if(40<value&&value<=59){
      return 'Average';
    }
    else if(0<=value&&value<=39){
      return 'Poor';
    }
    return 'Invalid';
  }
}
