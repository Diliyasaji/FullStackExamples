//JavaScript concepts
//literals
/*let details = {
    name: 'diliya saji',
    age: 23,
    status: 'happily single',
}
details.name = "Diliya Saji";
details['age'] = 24;
console.log(details);*/

//arrays
// let fruitNames = ['apple','banana'];
// fruitNames[2] = 3;
// fruitNames.push("orange");
// //fruitNames.pop(1);
// fruitNames.unshift("mango");
// //fruitNames.shift();
// fruitNames.forEach( item => console.log(item));
// //console.log(fruitNames);
// console.log(fruitNames.indexOf('banana'));
// console.log(fruitNames.sort());
// console.log(fruitNames.reverse());
// //console.log(fruitNames.join('-'));
// console.log(fruitNames.toString());
// //console.log(fruitNames.slice(1,3));
// console.log(fruitNames.splice(1,2,'kiwi','grape'));
// //console.log(fruitNames.includes('5'));
// console.log(fruitNames);
// console.log(fruitNames.length );

//functions
// function getSum(num1,num2){
//     return num1+num2;
// }

// getSum(console.log((getSum(5,2))));

//swap

// let num1 = 5;
// let num2 = 7;

// // let temp  = num1;
// // num1 = num2;
// // num2 = temp;

// [num1,num2] = [num2,num1];
// console.log("num1:",num1);
// console.log("num2:",num2);

//control flow and loops

// for(let i = 0; i<5; i++){
//     console.log(i);
// }

// let role = 'user';
// switch(role){
//     case 'admin':
//         console.log("hello admin");
//         break;
//     default:
//         console.log("unauthorized");
//         break;
// }

// let i = 0;
// do{
//     console.log(i);
//     i++;
// }while(i<2);

let countFrequency = 0;
let arr = [1,1,2,3,4,4,5,1,6,7,8,8,9];
for(let i=0;i<arr.length;i++){
    if(arr[i] === arr[i+1]){
            countFrequency++;
    }
    
}
console.log("Frequency of elements:",countFrequency);