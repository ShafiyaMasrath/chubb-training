let companyName="Tech solutions"
function displayCompany(){
  console.log(companyName)
}
displayCompany()
console.log(companyName)

//reference error
function displayEmployee(){
  let employeeName="Rahul"
  console.log(employeeName)
}
displayEmployee()
console.log(employeeName)

//block scope
if(true){
  let salary=50000
  let bonus=1000
  console.log(salary)
  console.log(bonus)
}
console.log(salary) //reference error
console.log(bonus) //reference error