Algoritmo Act3_Lecc9_Inc2
	Definir nume, i, Contador Como Entero
    
    Escribir "Ingrese un numero:"
    Leer nume
    
    Contador = 0
    
    Para i = 1 Hasta nume Hacer
        Si nume % i = 0 Entonces
            Contador = Contador + 1
        FinSi
    FinPara
    
    Si Contador = 2 Entonces
        Escribir "Es numero primo"
    SiNo
        Escribir "No es numero primo"
    FinSi
FinAlgoritmo