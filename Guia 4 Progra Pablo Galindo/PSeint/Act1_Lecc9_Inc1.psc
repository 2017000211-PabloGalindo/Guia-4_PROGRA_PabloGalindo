Algoritmo Act1_Lecc9_Inc1
	Definir pesoAcumulado, PesoManzana, contarManzanas Como Real
	pesoAcumulado=0;
	contarManzanas=0;
	Escribir "=====Báscula del Mercado====="
	
	Mientras pesoAcumulado<1000 Hacer
		Escribir "Ingrese el peso de la manzana en gramos (100-300)"
		Leer PesoManzana
		
		Si PesoManzana>=100 y PesoManzana<=300 Entonces
			pesoAcumulado=pesoAcumulado+PesoManzana
			Escribir "Peso actual: ", pesoAcumulado, " gramos"
			contarManzanas=contarManzanas+1
		SiNo
			Escribir "ERROR: Esa manzana no cumple con el peso acumulado"
		Fin Si
	Fin Mientras
	Escribir "¡META ALCANZADA! Ya tiene ",pesoAcumulado/1000, " kilos en la bolsa"
	Escribir "Usted Acumulo ", contarManzanas, " Manzanas"
FinAlgoritmo