// Example of block scope with let
// The variable declared with let inside the block is not accessible outside the block.

let salary=50000
if(true){
  let salary=80000

console.log("Inside block",salary)
}
console.log("Outside block",salary)
