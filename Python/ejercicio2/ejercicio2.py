from math import sqrt

calificacion = int(input("Usuario, ingrese la calificación: "))
if calificacion >= 0 and calificacion <= 20:
    print("Dentro del rango")

    if calificacion <= 10:
        print("Desaprobado")
    elif calificacion <= 13:
        print("Regular")
    elif calificacion <= 17:
        print("Bueno")
    else:
        print("Excelente")

    if calificacion >= 14 and calificacion % 2 == 0:
        print("¡Súper! Buen desempeño.")
    else:
        print("Necesita reforzar.")

    raiz = round(sqrt(calificacion), 2)
    potencia_cubica = calificacion ** 3

    print("Raíz cuadrada:", raiz)
    print("Potencia cúbica:", potencia_cubica)
else:
    print("Fuera del rango")
