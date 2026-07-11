function main() {
    let i = 4;
    let d = 4.0;
    let s = 'HackerRank ';

    // Leer las entradas
    const intInput = parseInt(readLine());
    const doubleInput = parseFloat(readLine());
    const stringInput = readLine();

    // Imprimir resultados
    console.log(i + intInput);
    console.log((d + doubleInput).toFixed(1));
    console.log(s + stringInput);
}