function numberToText(num) {
    if (num === 0) return "zero";

    const belowTwenty = [
        "", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
        "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen",
        "seventeen", "eighteen", "nineteen"
    ];
    const tens = [
        "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"
    ];
    const thousands = [
        "", "thousand", "million", "billion"
    ];

    function helper(n) {
        let result = "";
        if (n < 20) {
            result = belowTwenty[n];
        } else if (n < 100) {
            result = tens[Math.floor(n / 10)] + (n % 10 ? "-" + belowTwenty[n % 10] : "");
        } else if (n < 1000) {
            result = belowTwenty[Math.floor(n / 100)] + " hundred" + (n % 100 ? " " + helper(n % 100) : "");
        }
        return result;
    }

    let word = "";
    let i = 0;
    while (num > 0) {
        if (num % 1000 !== 0) {
            let chunk = helper(num % 1000);
            word = chunk + (chunk ? " " + thousands[i] : "") + (word ? ", " + word : "");
        }
        num = Math.floor(num / 1000);
        i++;
    }
    return word.trim();
}

// Example usage:
// console.log(numberToWords(123456789)); // "one hundred twenty-three million, four hundred fifty-six thousand, seven hundred eighty-nine"
