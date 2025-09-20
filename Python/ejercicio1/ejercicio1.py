while True:
    entrada = input("Estimado usuario, ingrese el precio del producto: S./ ")
    if entrada.strip() == "":
        print("No ingresó nada. Por favor, escriba un número.")
        continue
    try:
        precio_producto = float(entrada)
        break
    except ValueError:
        print("Entrada inválida. Debe ingresar un número válido.")

print("Estimado usuario, ingrese el código del producto:")
print("[1] Estudiante\n[2] Empleado\n[3] Cliente frecuente")


try:
    código = int(input("Código: "))
except ValueError:
    print("ENTRADA INVÁLIDA, INGRESE UN NÚMERO")
    exit()

precio_total = 0

if código == 1:
    print("DESCUENTO DE ESTUDIANTE\n¡Descuento del 10%!")
    precio_total = precio_producto * 0.90
elif código == 2:
    print("DESCUENTO DE EMPLEADO\n¡Descuento del 15%!")
    precio_total = precio_producto * 0.85
elif código == 3:
    print("DESCUENTO DE CLIENTE FRECUENTE\n¡Descuento del 20% para el cliente más fiel!")
    precio_total = precio_producto * 0.80
else:
    print("CÓDIGO INVÁLIDO")
    exit()

if precio_producto > 500:
    print("COMPRA MAYOR A S/500. Se aplica un 5% adicional.")
    precio_total *= 0.95

precio_total = round(precio_total, 2)

print("Total a pagar: S./", precio_total)