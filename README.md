# Seminario 5: Mundos Virtuales

## Ejercicios

### 1. ¿Qué funciones y propiedades se pueden usar en los scripts de Unity para llevar a cabo traslaciones, rotaciones y escalados tanto en espacio local como en espacio global?

   En espacio local, la traslación se puede hacer modificando `transform.localPosition` o usando `transform.Translate(v, Space.Self)`, que mueve el objeto según sus propios ejes. Para rotar se utilizan `transform.localRotation` o `transform.localEulerAngles`, y también `transform.Rotate(v, Space.Self)`. El escalado se controla con `transform.localScale`.

   En espacio global, la posición se maneja con `transform.position` o con `transform.Translate(v, Space.World)`, que mueve el objeto según los ejes del mundo. La rotación se puede modificar con `transform.rotation` o `transform.eulerAngles`, además de con `transform.Rotate(v, Space.World)` y `transform.RotateAround(punto, eje, ángulo)`, que permite girar el objeto alrededor de un punto concreto. Para el escalado existe `transform.lossyScale`, aunque es una propiedad de solo lectura.

### 2. Supón que aplicas las siguientes dos secuencias de transformaciones a un objeto en Unity mediante script:
   - Secuencia A: Escala el objeto al doble en el eje X (`Vector3(2, 1, 1)`) y posteriormente aplícale una rotación de 45º respecto al eje Z.
   - Secuencia B: Rota el objeto 45º respecto al eje Z y posteriormente aplícale un escalado al doble en el eje X (`Vector3(2, 1, 1)`).

### 3. ¿Obtendrías el mismo resultado en ambos casos? Justifica la respuesta geométricamente y mediante el álgebra matricial de transformaciones afines.

No se obtendría el mismo resultado porque, como ejemplo, si tenemos un cubo en la escena y le aplicamos la secuencia A, primero se estira sobre su eje X pasando a tener una forma más rectangular y luego quedaría rotado a 45º. Mientras que en la secuencia B, primero se rotaría 45º pero a la hora de hacer el escalado este no se aplicaría a los mismos puntos y tendría una forma distinta.

Mediante el álgebra matricial sabemos que el orden importa ya que la multiplicación de matrices no es conmutativa.

Matriz final en la secuencia A:  

![matriz secuencia A](./GIFs/3A.png)

Matriz final en la secuencia B:  

![matriz secuencia B](./GIFs/3B.png)

Como ambas matrices no son iguales entre sí podemos concluir en que no se obtendría el mismo resultado en ambos casos.

### 4. Dado un objeto con `Position (2, 0, -5)` y `Rotation (0, 90, 0)` en el Inspector, ¿cómo puedes calcular mediante código las coordenadas globales de un punto definido en su espacio local como P<sub>local</sub>=(1,1,1)? Indica la función específica de Unity que realiza esta operación.

   La función que realiza esta operación es `transform.TransformPoint`, que convierte un punto del espacio local del objeto al espacio global. En código sería `Vector3 pGlobal = transform.TransformPoint(new Vector3(1, 1, 1));`.

   El punto va pegado al objeto, así que se le aplican las mismas transformaciones: primero la rotación y después la traslación. Al girar 90º alrededor del eje Y, el punto `(1, 1, 1)` pasa a ser `(1, 1, -1)`, y al sumarle la posición `(2, 0, -5)` se obtiene P<sub>global</sub>=(3,1,-6).

### 5. Sitúa una esfera de radio 1 en el campo de visión de la cámara y configura mediante script el volumen de vista (frustum) de modo que quede recortada parcialmente por el plano de corte cercano (*Near Clip Plane*).

Para modificar el valor del plano de corte cercano usamos la propiedad ```nearClipPlane``` de la clase ```Camera```.

Así se ve la escena inicialmente:  

![escena 5](./GIFs/EscenaEj5.png)

Luego de configurar el volumen de vista durante la ejecución esto es lo que ve la cámara:  

![ej 5](./GIFs/Ejercicio5.png)

En la escena quedaría así:  

![ej 5 b](./GIFs/Ejercicio5B.png)

Se puede ver la esfera recortada.

### 6. Sitúa la esfera de radio 1 en el campo de visión de la cámara y configura mediante script el volumen de vista para que quede completamente fuera de la vista por estar por delante del plano cercano.

Volviendo a modificar el valor del plano de corte cercano conseguimos efectivamente que la esfera quede fuera de la vista.

Vista de la cámara:  

![ej 6](./GIFs/Ejercicio6.png)

Como se ve en la escena:  

![ej 6 b](./GIFs/Ejercicio6B.png)

### 7. ¿Cómo puedes modificar por código el ángulo de visión de la cámara en proyección en perspectiva? ¿Qué efecto visual produce disminuir significativamente dicho ángulo compensándolo con el alejamiento físico de la cámara respecto al objeto (efecto Dolly Zoom)?

- Para modificar por código el ángulo de visión de la cámara en proyección en perspectiva utilizamos la propiedad ```fieldOfView``` de la clase ```Camera```.

Ejemplo:
```csharp
    private Camera camara;

    void Start()
    {
        camara = GetComponent<Camera>();
        camara.fieldOfView = 30f;
    }
```

- El objeto se verá del mismo tamaño durante toda la secuencia mientras que el fondo se verá acercándose y volviéndose más grande.

### 8. Es correcta la siguiente afirmación: *"Para realizar la proyección al espacio 2D, en el inspector de la cámara, cambiaremos el valor de projection, asignándole el valor de orthographic"*. Indicar cómo se realiza esta misma operación desde un script en C#.

La afirmación es correcta.

![ej 8](./GIFs/Ejercicio8.png)

Para poder hacer esta operación desde un script podemos hacer lo siguiente:
```csharp
    private Camera camara;

    void Start()
    {
        camara = GetComponent<Camera>();
        // Activar la proyección ortográfica
        camara.orthographic = true;
    }
```

### 9. Especifica cómo realizar las siguientes operaciones de rotación utilizando exclusivamente la estructura Quaternion (evitando `Transform.Rotate` o el uso de ángulos de Euler directos):
   - Una rotación de 60º alrededor del eje Y global.
   - Orientar el eje frontal de un objeto hacia un punto objetivo en el espacio.
   - Una interpolación esférica suave entre dos orientaciones.

   Para la rotación de 60º alrededor del eje Y global se crea el giro con `Quaternion.AngleAxis(60f, Vector3.up)` y se multiplica por la izquierda de la rotación actual, ya que así el giro se aplica respecto a los ejes del mundo: `transform.rotation = Quaternion.AngleAxis(60f, Vector3.up) * transform.rotation;`.

   Para orientar el eje frontal hacia un punto objetivo se usa `Quaternion.LookRotation`, que recibe la dirección desde el objeto hasta el objetivo y devuelve la orientación en la que el eje Z local apunta hacia él: `transform.rotation = Quaternion.LookRotation(objetivo.position - transform.position);`.

   Para la interpolación esférica suave se usa `Quaternion.Slerp`, que calcula una orientación intermedia entre dos orientaciones según un valor `t` entre 0 y 1: `transform.rotation = Quaternion.Slerp(a, b, t);`.

### 10. ¿Cómo puedes averiguar la matriz de proyección en perspectiva que se ha usado para proyectar la escena al último frame renderizado desde la API de Unity?

La matriz de proyección se consulta mediante la propiedad `Camera.projectionMatrix`. Para que la cámara utilice perspectiva, su propiedad `orthographic` debe ser `false` (en el Inspector, **Projection = Perspective**).

```csharp
Camera cam = GetComponent<Camera>();
cam.orthographic = false;

Matrix4x4 projection = cam.projectionMatrix;
Debug.Log("Matriz de proyección en perspectiva:\n" + projection);
```

Si se necesita la matriz adaptada a la API gráfica de la plataforma, se puede calcular adicionalmente con `GL.GetGPUProjectionMatrix`. El parámetro `renderIntoTexture` debe ser `true` cuando esa matriz se vaya a utilizar para renderizar a una `RenderTexture`.

```csharp
Matrix4x4 gpuProjection = GL.GetGPUProjectionMatrix(
    projection,
    cam.targetTexture != null
);
Debug.Log("Matriz de proyección adaptada a GPU:\n" + gpuProjection);
```

Por lo tanto, se debe identificar `Camera.projectionMatrix`. `GL.GetGPUProjectionMatrix` es una operación adicional cuando interesa conocer la versión adaptada a la API gráfica, por ejemplo, la equivalente a la matriz de proyección que recibe un shader. La matriz exacta puede depender de la plataforma y del destino de renderizado.

---

### 11. ¿Cómo puedes averiguar la matriz de proyección ortográfica que se ha usado para proyectar la escena al último frame renderizado desde la API de Unity?

Se utiliza la misma propiedad, `Camera.projectionMatrix`, pero la cámara debe estar configurada en modo ortográfico: `orthographic = true` (**Projection = Orthographic**). En este modo, el tamaño del volumen de visión se controla mediante `orthographicSize`, el campo `fieldOfView` no determina la proyección.

```csharp
Camera cam = GetComponent<Camera>();
cam.orthographic = true;

Matrix4x4 projection = cam.projectionMatrix;
Debug.Log("Matriz de proyección ortográfica:\n" + projection);
```

Al igual que en el ejercicio 10, se puede obtener opcionalmente la matriz adaptada a la API gráfica:

```csharp
Matrix4x4 gpuProjection = GL.GetGPUProjectionMatrix(
    projection,
    cam.targetTexture != null
);
Debug.Log("Matriz ortográfica adaptada a GPU:\n" + gpuProjection);
```

La diferencia conceptual es que la proyección en perspectiva hace que los objetos más alejados se representen más pequeños, mientras que la ortográfica conserva su tamaño aparente independientemente de la distancia. Esta distinción coincide con la explicación de los apuntes de geometría sobre los dos tipos de proyección.

---

### 12. ¿Cómo puedes obtener la matriz de transformación entre el sistema de coordenadas local de un objeto y el sistema mundial (World)?

La propiedad es `Transform.localToWorldMatrix`, devuelve una matriz `Matrix4x4` que transforma puntos definidos en las coordenadas locales del objeto a coordenadas del mundo. En el pipeline gráfico corresponde a la **matriz de modelo (Model o M)**.

```csharp
Matrix4x4 model = transform.localToWorldMatrix;
Debug.Log("Matriz Model (Local -> World):\n" + model);
```

Para transformar un vértice local concreto se puede utilizar la misma matriz. Como se trata de un punto, se aplica una transformación de punto:

```csharp
Vector3 puntoLocal = new Vector3(0.5f, 0.5f, 0.5f);
Vector3 puntoMundial = model.MultiplyPoint3x4(puntoLocal);
Debug.Log("Punto en World: " + puntoMundial);
```

La matriz representa la combinación de traslación, rotación y escalado del objeto, incluyendo las transformaciones heredadas de sus padres. Las coordenadas locales describen la geometría del objeto y la matriz Model la ubica en el sistema mundial.

---

### 13. ¿Cómo puedes obtener la matriz para cambiar al sistema de referencia de vista (Camera/View space)? ¿Por qué los valores del eje Z cambian de signo en este espacio respecto al espacio mundial?

La matriz que transforma coordenadas del sistema mundial al sistema de referencia de la cámara se consulta mediante `Camera.worldToCameraMatrix`. En la terminología de gráficos 3D se denomina matriz de vista (**View o V**).

```csharp
Camera cam = GetComponent<Camera>();
Matrix4x4 view = cam.worldToCameraMatrix;
Debug.Log("Matriz View (World -> Camera):\n" + view);
```

**¿Por qué el eje Z tiene el signo contrario en el espacio de cámara?**

Unity utiliza convenciones distintas para el eje de avance del objeto y para el sistema de coordenadas de cámara. El vector `Transform.forward` apunta hacia el eje Z positivo local del objeto/cámara, mientras que el espacio de cámara sigue la convención de OpenGL, la cámara mira hacia el eje Z negativo. Por eso, un punto situado delante de la cámara suele tener una coordenada Z negativa después de aplicar `worldToCameraMatrix`.

No significa que el objeto haya cambiado su coordenada Z mundial ni que se haya desplazado físicamente. Se trata del mismo punto expresado en otro sistema de referencia, cuyo eje de profundidad está orientado en sentido contrario.

Se puede transformar un punto mundial al espacio de cámara y consultar su coordenada Z:

```csharp
Vector3 puntoMundial = /* posición mundial del punto */;
Vector3 puntoCamara = cam.worldToCameraMatrix.MultiplyPoint(puntoMundial);
Debug.Log("Punto en Camera: " + puntoCamara);
```

Si el punto está delante de la cámara, su coordenada Z en Camera será normalmente negativa.

---

### 14. Escribe un script en Unity que calcule la matriz completa de transformación modelo-vista-proyección (*M \* V \* P*) para un objeto determinado en la escena y la muestre por consola.
 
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

```math
\begin{pmatrix}
1.60307 & 0.00000 & 0.00000 & 0.00000 \\
0.00000 & 1.73205 & 0.00000 & -1.73205 \\
0.00000 & 0.00000 & 1.00060 & 9.40582 \\
0.00000 & 0.00000 & 1.00000 & 10.00000
\end{pmatrix}
```

### 15. Aplica una rotación en el `Start` de uno de los objetos de la escena y muestra en la consola o pantalla la matriz de cambio al sistema de referencias mundial resultante.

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

```math
\begin{pmatrix}
0.00000 & 0.00000 & 1.00000 & 0.00000 \\
0.00000 & 1.00000 & 0.00000 & 0.00000 \\
-1.00000 & 0.00000 & 0.00000 & 0.00000 \\
0.00000 & 0.00000 & 0.00000 & 1.00000
\end{pmatrix}
```


### 16. Explicita la matriz de transformación de modelo (M) 4×4 correspondiente a un objeto cuyo `Transform` en el Inspector indica: `Position (3, 1, 1)`, `Rotation (0, 0, 0)` y `Scale (2, 2, 2)`. Realiza la multiplicación matricial sobre el punto local `P=(0.5,0.5,0.5)` para obtener sus coordenadas en el espacio de mundo.

Matrices de transformaciones:

$$
T = \begin{pmatrix}
1 & 0 & 0 & 3 \\
0 & 1 & 0 & 1 \\
0 & 0 & 1 & 1 \\
0 & 0 & 0 & 1
\end{pmatrix}, \qquad
R = \begin{pmatrix}
1 & 0 & 0 & 0 \\
0 & 1 & 0 & 0 \\
0 & 0 & 1 & 0 \\
0 & 0 & 0 & 1
\end{pmatrix}, \qquad
S = \begin{pmatrix}
2 & 0 & 0 & 0 \\
0 & 2 & 0 & 0 \\
0 & 0 & 2 & 0 \\
0 & 0 & 0 & 1
\end{pmatrix}
$$

Matriz de transformación final:

```math
M = T \cdot R \cdot S =
\begin{pmatrix}
1 & 0 & 0 & 3 \\
0 & 1 & 0 & 1 \\
0 & 0 & 1 & 1 \\
0 & 0 & 0 & 1
\end{pmatrix}
\begin{pmatrix}
1 & 0 & 0 & 0 \\
0 & 1 & 0 & 0 \\
0 & 0 & 1 & 0 \\
0 & 0 & 0 & 1
\end{pmatrix}
\begin{pmatrix}
2 & 0 & 0 & 0 \\
0 & 2 & 0 & 0 \\
0 & 0 & 2 & 0 \\
0 & 0 & 0 & 1
\end{pmatrix}
=
\begin{pmatrix}
2 & 0 & 0 & 3 \\
0 & 2 & 0 & 1 \\
0 & 0 & 2 & 1 \\
0 & 0 & 0 & 1
\end{pmatrix}
```

Multiplicación matricial:

$$
P_{\text{mundo}} = M \cdot P = \begin{pmatrix}
2 & 0 & 0 & 3 \\
0 & 2 & 0 & 1 \\
0 & 0 & 2 & 1 \\
0 & 0 & 0 & 1
\end{pmatrix}
\begin{pmatrix}
0.5 \\
0.5 \\
0.5 \\
1
\end{pmatrix}
= \begin{pmatrix}
4 \\
2 \\
2 \\
1
\end{pmatrix}
$$

Por tanto, las coordenadas del punto en el espacio de mundo son (4, 2, 2).



### 17.  Crea una escena en Unity con los siguientes elementos: cámara principal, plano base (como suelo) y tres cubos de distinto color (rojo, verde, azul) colocados en posiciones distintas en el espacio. Realiza un script de depuración adjunto a la cámara que permita visualizar en consola o en pantalla las matrices de transformación (Model, View, Projection) y sus resultados aplicados sobre un vértice de cada cubo.

### Construcción de la escena

1. Crear una escena nueva y guardarla como `Ejercicios17y19`.
2. Mantener la `Main Camera` y comprobar que tiene el tag **MainCamera**.
3. Crear un `Plane` y dejarlo como suelo, con posición `(0, 0, 0)`.
4. Crear tres objetos `Cube`, renombrarlos `CuboRojo`, `CuboVerde` y `CuboAzul` y asignarles materiales de esos colores desde el Inspector.
5. Colocar los cubos en posiciones diferentes:

   | Objeto | Position | Scale |
   |---|---:|---:|
   | CuboRojo | `(-2, 0.5, 2)` | `(1, 1, 1)` |
   | CuboVerde | `(0, 0.5, 4)` | `(1, 1, 1)` |
   | CuboAzul | `(2, 0.5, 6)` | `(1, 1, 1)` |

6. Situar la cámara, en `(0, 5, -10)` y orientarla hacia los cubos y Rotation `(20, 0, 0)`.
7. Añadir una luz direccional si la escena no tiene iluminación suficiente.
8. Añadir `GraphicsPipelineDebugger.cs` al GameObject de la cámara principal.
9. En el array **Cubes**, establecer tamaño 3 y arrastrar los tres cubos.
10. Dejar `Vertex Index = 0`. El script consulta ese índice dentro de la malla de cada cubo.
11. Ejecutar la escena. El estado inicial se imprime en la consola y, si las matrices cambian, se realiza un nuevo volcado. También se puede elegir **Imprimir matrices M, V y P ahora** en el menú contextual del componente.

### Qué calcula el script

Para cada cubo obtiene:

- **Model (M):** `cube.localToWorldMatrix`, transforma Local a World.
- **View (V):** `targetCamera.worldToCameraMatrix`, transforma World a Camera.
- **Projection (P):** `targetCamera.projectionMatrix`, transforma Camera a Clip Space.

Se toma el vértice local de la malla y se expresa en coordenadas homogéneas con `w = 1`. Unity multiplica matrices por vectores en este orden:

`v_clip = P · V · M · v_local`

El programa registra los pasos intermedios:

1. `world = M * local`
2. `camera = V * world`
3. `clip = P * camera`
4. `NDC = clip / clip.w` (división perspectiva).
5. `WorldToScreenPoint(world)` para mostrar también la posición en píxeles de pantalla.

La matriz GPU ajustada se imprime aparte mediante `GL.GetGPUProjectionMatrix`. El cálculo de Clip Space y NDC del ejemplo usa `Camera.projectionMatrix`, que es la matriz de proyección de cámara independiente de esos ajustes específicos de API gráfica.

### Resultados obtenidos

![Ejecucion17](GIFs/ejer17.gif)

Al ejecutar, la consola debe mostrar las matrices `M`, `V` y `P`, y para cada cubo el vértice local elegido y sus resultados en World, Camera, Clip Space, NDC y pantalla. Los números concretos se copian de la consola de la ejecución final y se pueden añadir aquí:

| Cubo | Vértice local usado | World | Camera | Clip Space | NDC |
|---|---|---|---|---|---|
| Rojo | Índice 0 | (-1.50000, 0.00000, 2.50000, 1.00000) | (-1.50000, -0.42321, -13.45626, 1.00000) | (-2.09196, -0.73302, 12.86415, 13.45626) | (-0.15546, -0.05447, 0.95600, 1.00000) |
| Verde | Índice 0 | (0.50000, 0.00000, 4.50000, 1.00000) | (0.50000, 0.26083, -15.33564, 1.00000) | (0.69732, 0.45177, 14.74467, 15.33564) | (0.04547, 0.02946, 0.96146, 1.00000) |
| Azul | Índice 0 | (2.50000, 0.00000, 6.50000, 1.00000) | (2.50000, 0.94487, -17.21503, 1.00000) | (3.48660, 1.63656, 16.62518, 17.21503) | (0.20253, 0.09507, 0.96574, 1.00000) |

Tras ejecutar la escena en Unity, el script `GraphicsPipelineDebugger` ha mostrado correctamente las matrices Model (M), View (V) y Projection (P), así como los resultados de transformar un vértice de cada uno de los tres cubos.

En primer lugar, observamos que cada cubo posee una matriz Model diferente, debido a que están situados en posiciones distintas del espacio mundial. Sin embargo, las matrices View y Projection son comunes, puesto que los tres objetos son observados por la misma cámara y utilizan la misma configuración de proyección.

Al transformar los vértices desde el espacio local al espacio mundial, obtenemos las coordenadas correspondientes a la posición de cada cubo. Posteriormente, al aplicar la matriz View, las coordenadas pasan al sistema de referencia de la cámara. En este sistema, los tres vértices presentan coordenadas Z negativas, indicando que se encuentran delante de la cámara.

Finalmente, al aplicar la matriz Projection obtenemos las coordenadas Clip Space. Dividiendo sus componentes entre W conseguimos las coordenadas NDC (Normalized Device Coordinates), que permiten representar la posición de los vértices dentro del espacio normalizado de la pantalla.

Los resultados muestran cómo las matrices Model, View y Projection trabajan conjuntamente para transformar un vértice desde su sistema de referencia local hasta el espacio de proyección.

---

### 18. Dibuja en un programa de edición gráfica o diagrama el recorrido de las coordenadas de un vértice específico del cubo rojo a lo largo del pipeline gráfico:
    ```
    Local→World→Camera/View→Clip Space→NDC→Viewport/Screen
    ```

    Indica cómo cambia su valor en cada espacio y aplica la transformación manualmente a un punto (por ejemplo, el vértice `(0.5,0.5,0.5)`) registrando los resultados paso a paso.

![Recorrido del vértice del cubo rojo por el pipeline gráfico](GIFs/18.png)


### 19. En la escena del ejercicio 17, mueve o rota uno de los cubos y muestra cómo cambian los valores de su matriz de modelo. Rota la cámara y muestra cómo se modifica la matriz de vista. Cambia entre proyección ortográfica y perspectiva en tiempo de ejecución y compara las diferencias numéricas de los elementos de la matriz de proyección.

Se reutiliza `Ejercicios17y19` y el mismo `GraphicsPipelineDebugger.cs`. El script detecta cambios en las matrices de cámara y de los cubos y vuelve a imprimir los resultados. Para probar el cambio de proyección de forma automática, se puede marcar **Alternate Projection At Runtime** en el componente, la cámara alternará cada cierto número de segundos entre perspectiva y ortográfica. También se puede cambiar manualmente **Projection** en el Inspector mientras Play está activo.

### Prueba A: mover o rotar un cubo

1. Ejecutar la escena con la cámara en perspectiva.
2. Seleccionar uno de los cubos y modificar su Position o Rotation en el Inspector durante Play.
3. Consultar los nuevos resultados en la consola.

Cambia la matriz Model del cubo modificado. La matriz View y la matriz Projection no cambian porque la cámara permanece igual. Al variar Model, también cambian las coordenadas World, Camera, Clip y NDC de los vértices de ese cubo.

![Ejecucion19a](GIFs/ejer19a.gif)

### Prueba B: rotar la cámara

1. Restablecer el cubo o dejarlo en la nueva posición.
2. Durante Play, modificar la Rotation de la cámara principal.
3. Consultar el nuevo volcado.

Cambia la matriz View, ya que el sistema de referencia de la cámara ha cambiado. Las matrices Model de los cubos permanecen iguales si no se modifican sus Transform. La matriz Projection tampoco debería variar si no se cambia ningún parámetro de proyección ni el tamaño del viewport. Los resultados Camera, Clip y NDC de los vértices sí cambian al cambiar View.

![Ejecucion19b](GIFs/ejer19b.gif)

### Prueba C: cambiar de perspectiva a ortográfica

1. Con Play activo, cambiar **Projection** en el Inspector de la cámara, o marcar **Alternate Projection At Runtime** en el depurador.
2. Comparar los bloques `Projection (P)` impresos en ambos modos.

Cambia la matriz Projection. No tienen por qué cambiar las matrices Model de los cubos ni View si no se ha movido la cámara. En perspectiva, el tamaño aparente depende de la distancia al observador y la coordenada homogénea `w` interviene en la división perspectiva. En ortográfica no se produce esa reducción de tamaño con la distancia, se conservan las dimensiones aparentes.

![Ejecucion19c](GIFs/ejer19c.gif)

### Tabla de comparación para completar con la ejecución

| Acción realizada | Model (M) | View (V) | Projection (P) | Efecto en los vértices |
|---|---|---|---|---|
| Mover/rotar un cubo | Cambia el cubo afectado | No cambia | No cambia | Cambian World, Camera, Clip y NDC del cubo afectado |
| Rotar la cámara | No cambia | Cambia | No cambia | Cambian Camera, Clip y NDC de los objetos observados |
| Perspectiva → ortográfica | No cambia | No cambia | Cambia | Cambia Clip/NDC y la relación entre tamaño aparente y distancia |

**Conclusión:** las matrices Model, View y Projection representan etapas distintas del pipeline. Modificar un objeto afecta a Model; modificar la cámara afecta a View, cambiar el tipo o los parámetros de proyección afecta a Projection. El pipeline combina las tres para convertir los vértices locales de los objetos en posiciones de pantalla.

---

## Referencias

### Material docente proporcionado

- *Seminario-II-MundosVirtuales.pdf*
- *MundosVirtuales-Geoometría.pdf*: sistemas de referencia Local, Mundial y Cámara, matrices homogéneas, matrices de transformación y matriz de proyección ortogonal/perspectiva.
- *ResumenGraficos3D_Iluminacion.pdf*: contenido de iluminación.

### Documentación oficial de Unity

- [Camera.projectionMatrix](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Camera-projectionMatrix.html)
- [Camera.worldToCameraMatrix](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Camera-worldToCameraMatrix.html)
- [Transform.localToWorldMatrix](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Transform-localToWorldMatrix.html)
- [GL.GetGPUProjectionMatrix](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/GL.GetGPUProjectionMatrix.html)
- [Camera.orthographic](https://docs.unity3d.com/6000.5/Documentation/ScriptReference/Camera-orthographic.html)

## Autores
- Alejandro Feo Martín
- Andrés David Riera Rivera
- Daniel Palenzuela Álvarez
