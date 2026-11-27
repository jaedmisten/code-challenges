<?php
/*
 * 2026-11-27
 * Project Euler #10 - Summation of Primes
 * The sum of the primes below 10 is 2 + 3 + 5 + 7 = 17.
 * Find the sum of all the primes below two million.
 */
$sum = 2;
for ($i = 3; $i <= 2000000; $i = $i + 2) {
    if (isPrime($i)) {
        $sum += $i;
    }
}
echo $sum;

function isPrime(int $i) {
    if ($i % 2 === 0) {
        return false;
    }
    for ($j = 3; $j < $i; $j = $j + 2) {
        if ($i % $j === 0) {
            return false;
        }
    }
    return true;
}

?>