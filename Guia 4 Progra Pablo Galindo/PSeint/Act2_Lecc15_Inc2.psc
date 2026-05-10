Algoritmo Act2_Lecc15_Inc2
	Definir cantidadBcien, sumaTotal, valorBillete, i Como Entero
    cantidadCien <- 0
    sumaTotal <- 0
    
    Para i <- 1 Hasta 1000 Hacer
        Escribir "Ingrese el valor del billete ", i, " ($20, $50, $100):"
        Leer valorBillete
        
        Si valorBillete = 100 Entonces
            cantidadBcien <- cantidadBcien + 1
        FinSi
        
        sumaTotal <- sumaTotal + valorBillete
    FinPara
    
    Escribir "Total de billetes de $100 encontrados: ", cantidadBcien
    Escribir "Monto total de dinero en el fajo: $.", sumaTotal
FinAlgoritmo
