Algoritmo Act2_Lecc28_Inc2
	Definir opc, TotalBoletos Como Entero
    Definir TotalDinero Como Real
    
    TotalBoletos <- 0
    TotalDinero <- 0
    opc = 1
    
    Escribir "--- Sistema de Ventas: Rueda de la Fortuna ---"
    
    Mientras opc <> 0 Hacer
        Escribir "Seleccione tipo de boleto:"
        Escribir "1. Adulto ($15)"
        Escribir "2. Niño ($10)"
        Escribir "0. Cerrar caja y ver totales"
        Leer opc
        
        Segun opc Hacer
            1:
                TotalBoletos <- TotalBoletos + 1
                TotalDinero <- TotalDinero + 15
                Escribir "Boleto de adulto registrado!!"
            2:
                TotalBoletos <- TotalBoletos + 1
                TotalDinero <- TotalDinero + 10
                Escribir "Boleto de niño registrado!!"
            0:
                Escribir "CERRANDO EL SISTEMA..."
            De Otro Modo:
                Escribir "OPCION NO VALIDAA!!!"
        Fin Segun
        
        Escribir "Tienes: ", TotalBoletos, " boletos vendidos. Total: $", TotalDinero
        Escribir "--------------------------------------------"
    Fin Mientras
    
    Escribir "REPORTE FINAL:"
    Escribir "TOTAL de boletos vendidos: ", TotalBoletos
    Escribir "TOTAL de dinero cobrado: ", TotalDinero
FinAlgoritmo
