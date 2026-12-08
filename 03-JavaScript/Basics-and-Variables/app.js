
const productName = "Chocolate Cake";
const unitPrice = 120;
let quantity = 3;

const total = unitPrice * quantity;

console.log(productName);
console.log(total);

const resultText = document.getElementById("result");
resultText.textContent = productName + " - Total: " + total + " TL";