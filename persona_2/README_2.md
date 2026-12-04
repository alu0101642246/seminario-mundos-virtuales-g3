# Seminario - Mundos Virtuales

1. ¿Qué funciones y propiedades se pueden usar en los scripts de Unity para llevar a cabo traslaciones, rotaciones y escalados tanto en espacio local como en espacio global?

   En espacio local, la traslación se puede hacer modificando `transform.localPosition` o usando `transform.Translate(v, Space.Self)`, que mueve el objeto según sus propios ejes. Para rotar se utilizan `transform.localRotation` o `transform.localEulerAngles`, y también `transform.Rotate(v, Space.Self)`. El escalado se controla con `transform.localScale`.

   En espacio global, la posición se maneja con `transform.position` o con `transform.Translate(v, Space.World)`, que mueve el objeto según los ejes del mundo. La rotación se puede modificar con `transform.rotation` o `transform.eulerAngles`, además de con `transform.Rotate(v, Space.World)` y `transform.RotateAround(punto, eje, ángulo)`, que permite girar el objeto alrededor de un punto concreto. Para el escalado existe `transform.lossyScale`, aunque es una propiedad de solo lectura.

4. Dado un objeto con `Position (2, 0, -5)` y `Rotation (0, 90, 0)` en el Inspector, ¿cómo puedes calcular mediante código las coordenadas globales de un punto definido en su espacio local como P<sub>local</sub>=(1,1,1)? Indica la función específica de Unity que realiza esta operación.

   La función que realiza esta operación es `transform.TransformPoint`, que convierte un punto del espacio local del objeto al espacio global. En código sería `Vector3 pGlobal = transform.TransformPoint(new Vector3(1, 1, 1));`.

   El punto va pegado al objeto, así que se le aplican las mismas transformaciones: primero la rotación y después la traslación. Al girar 90º alrededor del eje Y, el punto `(1, 1, 1)` pasa a ser `(1, 1, -1)`, y al sumarle la posición `(2, 0, -5)` se obtiene P<sub>global</sub>=(3,1,-6).

9. Especifica cómo realizar las siguientes operaciones de rotación utilizando exclusivamente la estructura Quaternion (evitando `Transform.Rotate` o el uso de ángulos de Euler directos):
   - Una rotación de 60º alrededor del eje Y global.
   - Orientar el eje frontal de un objeto hacia un punto objetivo en el espacio.
   - Una interpolación esférica suave entre dos orientaciones.

   Para la rotación de 60º alrededor del eje Y global se crea el giro con `Quaternion.AngleAxis(60f, Vector3.up)` y se multiplica por la izquierda de la rotación actual, ya que así el giro se aplica respecto a los ejes del mundo: `transform.rotation = Quaternion.AngleAxis(60f, Vector3.up) * transform.rotation;`.

   Para orientar el eje frontal hacia un punto objetivo se usa `Quaternion.LookRotation`, que recibe la dirección desde el objeto hasta el objetivo y devuelve la orientación en la que el eje Z local apunta hacia él: `transform.rotation = Quaternion.LookRotation(objetivo.position - transform.position);`.

   Para la interpolación esférica suave se usa `Quaternion.Slerp`, que calcula una orientación intermedia entre dos orientaciones según un valor `t` entre 0 y 1: `transform.rotation = Quaternion.Slerp(a, b, t);`.

14. Escribe un script en Unity que calcule la matriz completa de transformación modelo-vista-proyección (*M \* V \* P*) para un objeto determinado en la escena y la muestre por consola.
 
```csharp
using UnityEngine;

public class MatrizMVP : MonoBehaviour
{
    void Start()
    {
        Camera camara = Camera.main;

        Matrix4x4 M = transform.localToWorldMatrix;
        Matrix4x4 V = camara.worldToCameraMatrix;
        Matrix4x4 P = camara.projectionMatrix;

        Matrix4x4 MVP = P * V * M; // en Unity se aplica en este orden

        Debug.Log("Matriz MVP: " + MVP);
    }
}
```

Matriz MVP:
```
   1.60307	0.00000	0.00000	0.00000
   0.00000	1.73205	0.00000	-1.73205
   0.00000	0.00000	1.00060	9.40582
   0.00000	0.00000	1.00000	10.00000
```

15. Aplica una rotación en el `Start` de uno de los objetos de la escena y muestra en la consola o pantalla la matriz de cambio al sistema de referencias mundial resultante.

```csharp
using UnityEngine;

public class MatrizMundo : MonoBehaviour
{
    void Start()
    {
        transform.Rotate(0f, 90f, 0f);

        Matrix4x4 matrizMundo = transform.localToWorldMatrix;

        Debug.Log("Matriz de cambio al sistema de referencia mundial:" + matrizMundo);
    }
}
```

Matriz de cambio al sistema de referencia mundial:
```
   0.00000	0.00000	1.00000	0.00000
   0.00000	1.00000	0.00000	0.00000
   -1.00000	0.00000	0.00000	0.00000
   0.00000	0.00000	0.00000	1.00000
```

18. Dibuja en un programa de edición gráfica o diagrama el recorrido de las coordenadas de un vértice específico del cubo rojo a lo largo del pipeline gráfico:
    `Local→World→Camera/View→Clip Space→NDC→Viewport/Screen`

    Indica cómo cambia su valor en cada espacio y aplica la transformación manualmente a un punto (por ejemplo, el vértice `(0.5,0.5,0.5)`) registrando los resultados paso a paso.

![Recorrido del vértice del cubo rojo por el pipeline gráfico](GIFs/18.png)
