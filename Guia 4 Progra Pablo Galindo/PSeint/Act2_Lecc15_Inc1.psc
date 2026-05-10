Algoritmo Act2_Lecc15_Inc1
	Definir contadorPrimos, sumaPrimos, i, j, divisores Como Entero
    contadorPrimos <- 0
    sumaPrimos <- 0
    
    Para i <- 1 Hasta 100 Hacer
        divisores <- 0
        Para j <- 1 Hasta i Hacer
            Si i % j = 0 Entonces
                divisores <- divisores + 1
            FinSi
        FinPara
        
        Si divisores = 2 Entonces 
            contadorPrimos <- contadorPrimos + 1
            sumaPrimos <- sumaPrimos + i
        FinSi
    FinPara
    
    Escribir "Cantidad de números primos: ", contadorPrimos
    Escribir "Suma total de números primos: ", sumaPrimos
FinAlgoritmo
