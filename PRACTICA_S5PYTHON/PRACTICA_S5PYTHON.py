def ejer1():
   precio = float(input("Ingrese el precio del producto: "))

# Mostrar menú de usuario
   print("Digita tu perfil para tu descuento:")
   print("1. Estudiante")
   print("2. Empleado")
   print("3. Cliente Frecuente")
   usuario = int(input("Opción: "))

# Calcular descuento según perfil
   descuento = 0

   if usuario == 1:
    descuento = precio * 0.10
   elif usuario == 2:
    descuento = precio * 0.15
   elif usuario == 3:
    descuento = precio * 0.20
   else:
    print("No se aplica descuento.")

   # Precio final con descuento aplicado
   precio_final = precio - descuento

   # Descuento adicional si supera 500
   if precio > 500:
    precio_final -= precio_final * 0.05

   # Mostrar resultado con 2 decimales
   print(f"El precio final del producto es: {precio_final:.2f}")



def ejer2():
    nota = int(input("Ingrese una nota del 0 al 20: "))
    if nota >= 0 and nota <=20:
       if nota <= 10:
        print("desaprobado")
       elif nota <=13:
           print("Regular")
       elif nota <=17:
           print("Bueno")
       else:
           print("Excelente")
       if nota >=14 and nota%2== 0:
            print("Buen desempeño con nota par")
       if nota % 2 !=0 or nota < 11:
            print("Necesita reforzar")
       import math
       raiz = math.sqrt(nota)
       potencia = nota ** 3

       print(f"La raiz cuadrada de la nota es: {raiz:.1f}")
       print(f"La nota elevada al cubo es: {potencia}")
    else: 
       print("Error: La nota debe estar entre 0 y 20")

ejer2()