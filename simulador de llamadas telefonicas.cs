


class SimuladorLlamadas :

  def __init__(self):
    self.espera = deque()
    self.activas = { }
self.historial = []
    self.id_actual = 1

  def registrar(self, numero, contacto):
    llamada = {
    "id": self.id_actual,
        "numero": numero,
        "contacto": contacto,
        "inicio": datetime.now().strftime("%H:%M:%S"),
    }
self.espera.append(llamada)
    print(f"Registrada [ID {self.id_actual}]: {contacto} ({numero})")
    self.id_actual += 1

  def atender(self):
    if not self.espera:
      return print("No hay llamadas en espera.")
    llamada = self.espera.popleft()
    self.activas[llamada["id"]] = llamada
    print(f"Atendiendo: {llamada}")

  def finalizar(self, id_ll):
    llamada = self.activas.pop(id_ll, None)
    if not llamada:
return print("ID no encontrado en activas.")
    llamada["fin"] = datetime.now().strftime("%H:%M:%S")
    self.historial.append(llamada)
    print(f"Finalizada: {llamada}")

  def mostrar_activas(self):
    print("Activas:", list(self.activas.values()) or "Ninguna")

  def recuperar_ultima(self):
    print(
        "Última finalizada:",
        self.historial[-1] if self.historial else "Historial vacío",
    )

  def buscar(self, dato):
    todas = list(self.espera) + list(self.activas.values()) + self.historial
    res = [
        l
        for l in todas
        if dato.lower() in f"{l['id']} {l['numero']} {l['contacto']}".lower()
    ]
    print("Resultados:", res or "Sin coincidencias")

  def eliminar(self, id_ll):
    if self.activas.pop(id_ll, None):
      return print("Eliminada de activas.")
    for lista in (self.espera, self.historial):
      for l in list(lista):
        if l["id"] == id_ll:
          lista.remove(l)
          return print("Llamada eliminada.")
    print("ID no encontrado.")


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

while True:
  op = input(
      "\n1.Registrar 2.Atender 3.Finalizar 4.Activas 5.Última 6.Buscar 7.Eliminar"
      " 8.Salir: "
  )
  if op == "8":
    break
  if op in opciones:
opciones[op]()