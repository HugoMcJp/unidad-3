
from collections import deque  # Importa 'deque' para manejar una Cola (FIFO)
from datetime import datetime  # Importa 'datetime' para obtener la hora exacta


class SimuladorLlamadas:

  # Constructor: inicializa las estructuras de datos del simulador
  def __init__(self):
    self.espera = deque()  # Cola (FIFO): la primera llamada en entrar es la primera en atenderse
    self.activas = {}      # Diccionario {id: llamada}: acceso instantáneo a llamadas en curso
    self.historial = []    # Pila (LIFO): apila llamadas terminadas para recuperar la última rápido
    self.id_actual = 1     # Contador autoincremental para asignar un ID único a cada llamada

  # 1. Crea una llamada nueva y la forma al final de la cola de espera
  def registrar(self, numero, contacto):
    llamada = {
        "id": self.id_actual,
        "numero": numero,
        "contacto": contacto,
        "inicio": datetime.now().strftime("%H:%M:%S"),  # Guarda hora:minuto:segundo
    }
    self.espera.append(llamada)  # Agrega al final de la cola
    print(f"Registrada [ID {self.id_actual}]: {contacto} ({numero})")
    self.id_actual += 1

  # 2. Toma la llamada más antigua en espera y la pasa a activas
  def atender(self):
    if not self.espera:  # Si la cola está vacía, avisa y sale del método
      return print("No hay llamadas en espera.")
    llamada = self.espera.popleft()          # Saca el primer elemento de la cola (el más antiguo)
    self.activas[llamada["id"]] = llamada    # La guarda en el diccionario de activas usando su ID
    print(f"Atendiendo: {llamada}")

  # 3. Cierra una llamada activa, registra su hora de fin y la apila en el historial
  def finalizar(self, id_ll):
    llamada = self.activas.pop(id_ll, None)  # Busca y saca la llamada de 'activas' (None si no existe)
    if not llamada:
      return print("ID no encontrado en activas.")
    llamada["fin"] = datetime.now().strftime("%H:%M:%S")  # Marca hora de finalización
    self.historial.append(llamada)  # Apila al final de la lista (cima de la pila)
    print(f"Finalizada: {llamada}")

  # 4. Muestra todas las llamadas que están actualmente en curso
  def mostrar_activas(self):
    print("Activas:", list(self.activas.values()) or "Ninguna")

  # 5. Consulta la cima de la pila (-1) para ver la última llamada que terminó
  def recuperar_ultima(self):
    print(
        "Última finalizada:",
        self.historial[-1] if self.historial else "Historial vacío",
    )

  # 6. Busca coincidencias por ID, número o nombre en todas las estructuras a la vez
  def buscar(self, dato):
    todas = list(self.espera) + list(self.activas.values()) + self.historial  # Une todo en una lista
    res = [
        l
        for l in todas
        if dato.lower() in f"{l['id']} {l['numero']} {l['contacto']}".lower()
    ]  # Filtra sin importar mayúsculas/minúsculas
    print("Resultados:", res or "Sin coincidencias")

  # 7. Elimina definitivamente una llamada por su ID sin importar en qué estado esté
  def eliminar(self, id_ll):
    if self.activas.pop(id_ll, None):  # Primero intenta borrarla de activas
      return print("Eliminada de activas.")
    for lista in (self.espera, self.historial):  # Si no estaba activa, revisa espera e historial
      for l in list(lista):  # Itera sobre una copia para poder borrar elementos de forma segura
        if l["id"] == id_ll:
          lista.remove(l)
          return print("Llamada eliminada.")
    print("ID no encontrado.")


# Instancia del simulador y diccionario que mapea cada opción del menú con su función
sim = SimuladorLlamadas()
opciones = {
    "1": lambda: sim.registrar(input("Número: "), input("Contacto: ")),
    "2": sim.atender,
    "3": lambda: sim.finalizar(int(input("ID a finalizar: "))),
    "4": sim.mostrar_activas,
    "5": sim.recuperar_ultima,
    "6": lambda: sim.buscar(input("Buscar (ID/Número/Nombre): ")),
    "7": lambda: sim.eliminar(int(input("ID a eliminar: "))),
}

# Bucle infinito del menú principal hasta que el usuario elija "8"
while True:
  op = input(
      "\n1.Registrar 2.Atender 3.Finalizar 4.Activas 5.Última 6.Buscar 7.Eliminar"
      " 8.Salir: "
  )
  if op == "8":
    break  # Rompe el ciclo y termina el programa
  if op in opciones:
    opciones[op]()  # Ejecuta la función correspondiente a la tecla presionada
