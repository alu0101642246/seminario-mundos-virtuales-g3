# Seminario - Mundos Virtuales

2. Supón que aplicas las siguientes dos secuencias de transformaciones a un objeto en Unity mediante script:
   - Secuencia A: Escala el objeto al doble en el eje X (`Vector3(2, 1, 1)`) y posteriormente aplícale una rotación de 45º respecto al eje Z.
   - Secuencia B: Rota el objeto 45º respecto al eje Z y posteriormente aplícale un escalado al doble en el eje X (`Vector3(2, 1, 1)`).
3. ¿Obtendrías el mismo resultado en ambos casos? Justifica la respuesta geométricamente y mediante el álgebra matricial de transformaciones afines.

No se obtendría el mismo resultado porque, como ejemplo, si tenemos un cubo en la escena y le aplicamos la secuencia A, primero se estira sobre su eje X pasando a tener una forma más rectangular y luego quedaría rotado a 45º. Mientras que en la secuencia B, primero se rotaría 45º pero a la hora de hacer el escalado este no se aplicaría a los mismos puntos y tendría una forma distinta.

Mediante el álgebra matricial sabemos que el orden importa ya que la multiplicación de matrices no es conmutativa.

Matriz final en la secuencia A:
![matriz secuencia A](./GIFs/3A.png)

Matriz final en la secuencia B:
![matriz secuencia B](./GIFs/3B.png)

Como ambas matrices no son iguales entre sí podemos concluir en que no se obtendría el mismo resultado en ambos casos.

5. Sitúa una esfera de radio 1 en el campo de visión de la cámara y configura mediante script el volumen de vista (frustum) de modo que quede recortada parcialmente por el plano de corte cercano (*Near Clip Plane*).

Para modificar el valor del plano de corte cercano usamos la propiedad ```nearClipPlane``` de la clase ```Camera```.

Así se ve la escena inicialmente:
![escena 5](./GIFs/EscenaEj5.png)

Luego de configurar el volumen de vista durante la ejecución esto es lo que ve la cámara:
![ej 5](./GIFs/Ejercicio5.png)

En la escena quedaría así:
![ej 5 b](./GIFs/Ejercicio5B.png)

Se puede ver la esfera recortada.

6. Sitúa la esfera de radio 1 en el campo de visión de la cámara y configura mediante script el volumen de vista para que quede completamente fuera de la vista por estar por delante del plano cercano.

Volviendo a modificar el valor del plano de corte cercano conseguimos efectivamente que la esfera quede fuera de la vista.

Vista de la cámara:
![ej 6](./GIFs/Ejercicio6.png)

Como se ve en la escena:
![ej 6 b](./GIFs/Ejercicio6B.png)

7. ¿Cómo puedes modificar por código el ángulo de visión de la cámara en proyección en perspectiva? ¿Qué efecto visual produce disminuir significativamente dicho ángulo compensándolo con el alejamiento físico de la cámara respecto al objeto (efecto Dolly Zoom)?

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

8. Es correcta la siguiente afirmación: *"Para realizar la proyección al espacio 2D, en el inspector de la cámara, cambiaremos el valor de projection, asignándole el valor de orthographic"*. Indicar cómo se realiza esta misma operación desde un script en C#.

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


16. Explicita la matriz de transformación de modelo (M) 4×4 correspondiente a un objeto cuyo `Transform` en el Inspector indica: `Position (3, 1, 1)`, `Rotation (0, 0, 0)` y `Scale (2, 2, 2)`. Realiza la multiplicación matricial sobre el punto local `P=(0.5,0.5,0.5)` para obtener sus coordenadas en el espacio de mundo.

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