# Kawaii Sitting

3.0.0 · Sin publicar

Elige entre 26 poses para VRChat. Los conjuntos femenino y masculino incluyen cada uno 3 poses para silla y 6 para el suelo. Comparten 8 poses para tumbarse o hacer reverencias.

- [Página del producto en BOOTH](https://yunisaki.booth.pm/items/3611536)
- [Historial de cambios](CHANGELOG.md)

## Actualizar desde versiones anteriores

1. Guarda la escena actual, haz una copia de seguridad de todo el proyecto de Unity y trabaja en una copia.
2. Si instalaste la versión anterior directamente en el avatar, conserva por ahora su configuración. Deja cualquier prefab de integración en su sitio.
3. Si usas Kawaii Posing, actualízalo primero a la versión 3.2.1 o posterior en ALCOM o VCC.
4. Importa el instalador como se indica a continuación. En «Migrar desde la versión anterior», comprueba el nombre del producto y, si hay datos de tu avatar, su destino. Si se detectan archivos añadidos o modificados, se detiene la migración.
5. Solo con tu autorización, el instalador traslada `UserGeneratedData`, si existe, a `Assets/UniSakiStudio/KawaiiSitting_UserGeneratedData` para proteger tus datos. Después mueve la carpeta anterior `Assets/UniSakiStudio/KawaiiSitting` y el archivo `KawaiiSitting.meta` a la papelera de reciclaje y añade la nueva versión. Si cancelas, los datos anteriores quedan intactos.

El prefab de integración anterior y el nuevo comparten el mismo GUID. Las referencias pueden perderse temporalmente. No sobrescribas escenas ni prefabs hasta que finalice la instalación y se restablezcan las ubicaciones y referencias originales. No vuelvas a añadir un prefab ya colocado.

**Si instalaste directamente la versión anterior**, instala el paquete nuevo, haz clic derecho en el avatar en Hierarchy y elige “Unisaki Studio” → “Añadir Kawaii Sitting (mujer)” o “Añadir Kawaii Sitting (hombre)”. Antes del precálculo, revisa los ajustes que se muestran y confirma que quieres quitarlos. Si cancelas, la herramienta no se añadirá al avatar.

Esta operación afecta a los ajustes de la capa Base, los menús y los parámetros anteriores. Se asignan al avatar copias de los menús y parámetros necesarios. Los archivos originales se conservan.

Si ya añadiste la nueva herramienta, puedes quitar los ajustes anteriores en el Inspector del avatar o de Kawaii Sitting. Si otros productos comparten la configuración anterior, sigue las indicaciones en pantalla sin quitar todos los ajustes a la vez.

## Instalación

1. Descomprime el ZIP que compraste e importa `可愛い座りツール.unitypackage` en Unity. Sigue las indicaciones para configurar la licencia y los paquetes.
2. Haz clic derecho en el avatar en Hierarchy y selecciona “Añadir Kawaii Sitting (mujer)” o “Añadir Kawaii Sitting (hombre)” en “Unisaki Studio”. Previsualiza las poses en el Inspector antes de subir tu avatar.

Actualiza a la vez el producto y Unisaki Posing System en ALCOM o VCC.

Unisaki Posing System `^3.3.4`

Requisitos: Unity 2022.3, VRChat Avatars SDK 3.10.4 o posterior, Modular Avatar 1.x desde 1.16.2 y NDMF 1.x desde 1.14.8. Actualiza los paquetes necesarios juntos con VCC o ALCOM.

## Controles básicos dentro del juego

En Expressions, elige una pose para cada posición (silla, suelo y tumbado). Cambia la altura de la cabeza para pasar de una a otra. También funciona en sillas sin la acción Sit.

| Menú | Poses |
| --- | --- |
| [Silla] Mujer | Sentado normal · Cruce de piernas · De rodillas |
| [Suelo] Mujer | Piernas cruzadas · Sobre los talones · Piernas extendidas · Rodillas arriba · Una rodilla arriba · Sentado en W |
| [Silla] Hombre | Sentado normal · Cruce de piernas · De rodillas |
| [Suelo] Hombre | Piernas cruzadas · Sobre los talones · Piernas extendidas · Rodillas arriba · Una rodilla arriba · Tobillos cruzados |
| Posturas para dormir | Postración · Reverencia de rodillas · Boca arriba · Tumbado, piernas cruzadas · En estrella · Boca abajo · Almohada de brazo D · Almohada de brazo I |

Activa o desactiva la fijación de cabeza, brazos y pies para decidir qué partes siguen tus movimientos. Con «Fijar pies» puedes mover la cabeza mientras la parte inferior del cuerpo mantiene la pose. Para reflejar una pose o ajustar su altura, activa antes en Unity las funciones correspondientes.

## Dónde se configura

| Pestaña | Ajustes principales |
| --- | --- |
| Funciones | Menús del juego, Modo foto, respiración, iconos y comprobación del consumo de parámetros |
| Poses | Poses en uso, búsqueda, adición, orden, vista previa y ajuste de animación |
| Configuración del avatar | Correcciones del cuerpo, poses originales o movimientos propios y preajustes |

Activa las funciones que necesites antes de subir el avatar. Los elementos con «Abrir ajustes» pueden mostrar debajo sus ajustes detallados.

## Idioma de la interfaz y documentación sin conexión

Elige el idioma en «Language / 言語», arriba del Inspector. Una sola selección controla el Inspector y los menús VRChat generados. Vuelve a subir el avatar para cambiar el idioma dentro del juego.

Sin una selección explícita se usa el idioma del ordenador; si no está disponible, se utiliza inglés. Se admiten Windows, macOS y Linux. La última elección se guarda en EditorPrefs y se reutiliza en otros proyectos del mismo usuario del sistema en este ordenador. Todas las herramientas de poses y los avatares usan el mismo idioma. Cambiarlo en el Inspector de cualquier herramienta actualiza la preferencia común; se ignoran las elecciones de idioma de cada avatar. No se sincroniza con otros ordenadores. El almacenamiento de las licencias no cambia. El botón de idioma solo aparece en la confirmación inicial de instalación cuando no hay un idioma guardado. Los cambios posteriores se realizan en el Inspector.

[🌐](../index.html)

## Comprobar y ajustar las poses

«Vista previa» de cada pose en «Poses» muestra la postura en Scene. Abre «Ajuste de animación» para ajustar la orientación del cuerpo y las articulaciones mientras ves el resultado, y guarda.

La búsqueda por nombre, la adición de varias animaciones y el cambio de orden también se hacen en «Poses». Desactiva o elimina las poses que no necesites.

La vista previa sencilla no ejecuta la compilación de MA ni NDMF, así que comprueba también el resultado final, con ropa y otros sistemas, después de compilar el avatar.

### Ajustar a las proporciones

Puedes usar el ajuste automático incluido, aunque no todas las poses necesitan IK. «Activar ajuste automático de extremidades» controla el conjunto y «Activar IK para esta pose» cada entrada.

«Integrar IK en los ajustes» escribe el resultado actual en una animación nueva y desactiva IK para esa pose. Después puedes retocarla a mano. Requiere ajuste global y de la pose activos y reglas IK aplicables.

### Iconos de las poses

Activa «Generar iconos de poses» en «Funciones» para añadir imágenes de las poses al menú del juego. La generación de imágenes alarga la compilación. Para ahorrar espacio, activa «Reducir el tamaño de los iconos». Para Android no se generan iconos de poses.

### Altura pies y Altura suelo

Activa en Unity los elementos que quieras en «Funciones > Funciones del menú» para añadirlos al menú «Ajustes» de VRChat.

- **Altura pies**: ajusta la altura del lado de los pies conservando la posición de la cabeza. Úsala cuando los pies se hundan en el suelo o floten, o para igualar la altura con tu pareja.
- **Altura suelo**: mueve verticalmente todo el cuerpo, cabeza incluida. 50% es la altura original, 0% son 3m por debajo y 100% son 3m por encima. Para volver a la altura original, devuelve el valor a cerca de 50%.

### Modo foto

Puedes mover tu avatar a un lugar donde lo veas, ajustar su dirección y hacer fotos.

1. En Unity, activa «Funciones > Funciones del menú > Modo foto».
2. En VRChat abre «Modo foto» y escoge la pose que quieras en «Elegir pose».
3. «Distancia» mueve el avatar hasta 3m hacia delante. Con distancia mayor que 0, el avatar mira hacia ti.
4. Gíralo con «Dirección» y, cuando esté en su sitio, activa «Fijar pies» si lo necesitas. Los pies no se fijan automáticamente al empezar, para que puedas ajustar primero la posición.
5. Al terminar las fotos, pulsa «Salir de foto». Se restablecen distancia y dirección y se liberan los pies.

Si añadiste «Sin gestos» al menú, también puedes cambiar la forma de las manos dentro del Modo foto.

Si solo cambias la posición y la dirección en tu propia vista, el Modo foto no usa parámetros sincronizados. Para mostrar la misma posición y dirección a otras personas, activa en Unity «Funciones > Funciones prácticas > Sincronizar el Modo foto».

Si tu propia cabeza desaparece al acercarse y dificulta las fotos, activa «Mantener la cabeza visible en Modo foto». Se aplica a tu propia vista durante las fotos y recupera la visualización normal al salir.

### Reflejar y Sin gestos

- **Reflejar**: activa «Funciones > Funciones del menú > Reflejar» y cambia la pose entre izquierda y derecha desde el menú de VRChat.
- **Sin gestos**: activa «Funciones > Funciones del menú > Sin gestos». Al activarlo en VRChat, la forma de los dedos definida en la pose se mantiene aunque aprietes los mandos.

### Reducir deformaciones por la rotación de cabeza

Activa «Funciones > Funciones prácticas > Reducir deformaciones por la rotación de cabeza». Úsalo cuando, al desactivar «Fijar cabeza», el cuerpo se deforma porque la orientación de la cabeza difiere de la de la pose original.

## Precálculo

«Actualizar precálculo» guarda los menús y animaciones generados para reutilizarlos y acelerar la compilación del avatar. Sin precálculo, la compilación normal genera los datos necesarios.

Después de cambiar poses o funciones, revisa «Comprobar configuración» en Inspector y, si usas precálculo, actualízalo. Ocultar una advertencia no actualiza los datos generados.

## Notas de uso

- No admite bloqueo de poses con seguimiento de cuerpo completo.
- Proporciones, ropa y modificaciones pueden necesitar retoques.
- Capas Base especiales u otras herramientas pueden no integrarse bien. Revisa «Configuración del avatar > Integrar bloqueos de seguimiento con otras herramientas» si fallan los bloqueos.
- Movimiento y giro del Modo foto y Altura suelo también corrigen movimientos estándar o propios sin selección. Verifica vista y movimientos reemplazados en el cliente VRChat.
- Desactivar el balanceo de VRChat solo afecta al reposo estándar, no a todas las otras causas.

Al informar de fallos, incluye versiones del producto, Unisaki Posing System, Unity, VRChat SDK, Modular Avatar y NDMF, el avatar, los pasos exactos y el error de Console.

[https://help.unisakistudio.jp/](https://help.unisakistudio.jp/)

## Condiciones de uso

Usa este producto solo después de aceptar sus condiciones de uso, elaboradas con la licencia VN3.

- [日本語 · PDF](../../../Documents/%E5%8F%AF%E6%84%9B%E3%81%84%E5%BA%A7%E3%82%8A%E3%83%84%E3%83%BC%E3%83%AB%E5%88%A9%E7%94%A8%E8%A6%8F%E7%B4%84%EF%BC%88%E6%97%A5%E6%9C%AC%E8%AA%9E%E7%89%88%EF%BC%89.pdf)
- [English · PDF](../../../Documents/KawaiiSettingTermsOfUse%28English%29.pdf)
