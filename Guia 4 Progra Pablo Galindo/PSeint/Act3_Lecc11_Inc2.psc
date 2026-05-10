Algoritmo Act3_Lecc11_Inc2
	Definir suma, num Como Entero
    suma <- 0
    
    Repetir
        Escribir "Ingrese un número para sumar (9 para salir):"
        Leer num
        
        Si num <> 9 Entonces
            suma <- suma + num
        FinSi
        
    Hasta Que num == 9
    
    Escribir "La suma total es: ", suma
FinAlgoritmo
