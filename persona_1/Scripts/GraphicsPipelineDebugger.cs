using UnityEngine;

/// <summary>
/// Depurador del pipeline Model -> World -> View -> Clip -> NDC -> Screen.
/// Colocar en la cámara principal y asignar los tres cubos en el Inspector.
/// Sirve para los ejercicios 17 y 19.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public class GraphicsPipelineDebugger : MonoBehaviour
{
    [Header("Referencias de la escena")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Transform[] cubes = new Transform[0];

    [Header("Vértice que se seguirá")]
    [Min(0)]
    [SerializeField] private int vertexIndex = 0;

    [Header("Registro automático de cambios")]
    [SerializeField] private bool logOnStart = true;
    [SerializeField] private bool logWhenMatricesChange = true;
    [Min(0f)]
    [SerializeField] private float minimumSecondsBetweenLogs = 0.35f;
    [Min(0.0000001f)]
    [SerializeField] private float comparisonEpsilon = 0.00001f;

    [Header("Ejercicio 19: alternar proyección durante Play")]
    [Tooltip("Si está activo, la cámara alterna entre perspectiva y ortográfica mientras se ejecuta la escena.")]
    [SerializeField] private bool alternateProjectionAtRuntime;
    [Min(0.25f)]
    [SerializeField] private float secondsBetweenProjectionChanges = 4f;

    private Matrix4x4 previousView;
    private Matrix4x4 previousProjection;
    private Matrix4x4[] previousModels = new Matrix4x4[0];
    private bool hasSnapshot;
    private float nextAllowedLogTime;
    private float nextProjectionSwitchTime;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = GetComponent<Camera>();
        }
    }

    private void Start()
    {
        if (targetCamera == null)
        {
            Debug.LogError("GraphicsPipelineDebugger necesita una cámara.", this);
            enabled = false;
            return;
        }

        if (logOnStart)
        {
            PrintPipeline("Estado inicial");
        }

        CacheMatrices();
        nextProjectionSwitchTime = Time.time + Mathf.Max(0.25f, secondsBetweenProjectionChanges);
    }

    private void Update()
    {
        if (!alternateProjectionAtRuntime || targetCamera == null)
        {
            return;
        }

        if (Time.time >= nextProjectionSwitchTime)
        {
            targetCamera.orthographic = !targetCamera.orthographic;
            Debug.Log(
                $"[Ejercicio 19] Cambio de proyección: " +
                $"{(targetCamera.orthographic ? "ORTOGRÁFICA" : "PERSPECTIVA")}",
                targetCamera
            );

            nextProjectionSwitchTime = Time.time + Mathf.Max(0.25f, secondsBetweenProjectionChanges);
        }
    }

    private void LateUpdate()
    {
        if (!logWhenMatricesChange || !hasSnapshot || targetCamera == null)
        {
            return;
        }

        if (Time.time < nextAllowedLogTime)
        {
            return;
        }

        if (AnyMatrixChanged())
        {
            PrintPipeline("Cambio detectado en la escena");
            CacheMatrices();
            nextAllowedLogTime = Time.time + Mathf.Max(0f, minimumSecondsBetweenLogs);
        }
    }

    [ContextMenu("Imprimir matrices M, V y P ahora")]
    private void PrintPipelineFromInspector()
    {
        if (targetCamera == null)
        {
            targetCamera = GetComponent<Camera>();
        }

        if (targetCamera == null)
        {
            Debug.LogError("No se ha encontrado la cámara que se va a inspeccionar.", this);
            return;
        }

        PrintPipeline("Volcado manual desde el Inspector");
        CacheMatrices();
    }

    private void PrintPipeline(string reason)
    {
        Matrix4x4 view = targetCamera.worldToCameraMatrix;
        Matrix4x4 projection = targetCamera.projectionMatrix;
        Matrix4x4 gpuProjection = GL.GetGPUProjectionMatrix(
            projection,
            targetCamera.targetTexture != null
        );

        Debug.Log(
            $"========== PIPELINE 3D: {reason} ==========\n" +
            $"Cámara: {targetCamera.name}\n" +
            $"Tipo de proyección: {(targetCamera.orthographic ? "Ortográfica" : "Perspectiva")}\n" +
            $"View (V) - World a Camera:\n{view}\n" +
            $"Projection (P) - Camera a Clip:\n{projection}\n" +
            $"GPU Projection (ajustada a la API gráfica):\n{gpuProjection}",
            targetCamera
        );

        if (cubes == null || cubes.Length == 0)
        {
            Debug.LogWarning("No hay cubos asignados. Arrastra los tres cubos al array Cubes del Inspector.", this);
            return;
        }

        for (int i = 0; i < cubes.Length; i++)
        {
            Transform cube = cubes[i];
            if (cube == null)
            {
                Debug.LogWarning($"El elemento {i} del array Cubes está vacío.", this);
                continue;
            }

            MeshFilter meshFilter = cube.GetComponent<MeshFilter>();
            if (meshFilter == null || meshFilter.sharedMesh == null)
            {
                Debug.LogWarning($"{cube.name} no tiene un MeshFilter con una malla asignada.", cube);
                continue;
            }

            Vector3[] vertices = meshFilter.sharedMesh.vertices;
            if (vertexIndex < 0 || vertexIndex >= vertices.Length)
            {
                Debug.LogWarning(
                    $"El índice de vértice {vertexIndex} no es válido para {cube.name}. " +
                    $"La malla tiene {vertices.Length} vértices (índices 0 a {vertices.Length - 1}).",
                    cube
                );
                continue;
            }

            Matrix4x4 model = cube.localToWorldMatrix;
            Vector3 localVertex3 = vertices[vertexIndex];
            Vector4 localVertex = new Vector4(localVertex3.x, localVertex3.y, localVertex3.z, 1f);

            // Unity usa esta secuencia con vectores columna: P * V * M * v.
            Vector4 worldVertex = model * localVertex;
            Vector4 cameraVertex = view * worldVertex;
            Vector4 clipVertex = projection * cameraVertex;

            string ndcText;
            if (Mathf.Abs(clipVertex.w) > 0.000001f)
            {
                Vector4 ndc = clipVertex / clipVertex.w;
                ndcText = ndc.ToString("F5");
            }
            else
            {
                ndcText = "No calculable: w es aproximadamente cero";
            }

            Vector3 worldPosition = new Vector3(worldVertex.x, worldVertex.y, worldVertex.z);
            Vector3 screenPosition = targetCamera.WorldToScreenPoint(worldPosition);

            Debug.Log(
                $"---------- {cube.name} | Vértice {vertexIndex} ----------\n" +
                $"Model (M) - Local a World:\n{model}\n" +
                $"Vértice Local (x,y,z,1): {localVertex.ToString("F5")}\n" +
                $"Resultado World (M * v): {worldVertex.ToString("F5")}\n" +
                $"Resultado Camera (V * M * v): {cameraVertex.ToString("F5")}\n" +
                $"Clip Space (P * V * M * v): {clipVertex.ToString("F5")}\n" +
                $"NDC (división por w): {ndcText}\n" +
                $"Pantalla (píxeles x,y; z = distancia de cámara): {screenPosition.ToString("F3")}",
                cube
            );
        }
    }

    private bool AnyMatrixChanged()
    {
        if (!ApproximatelyEqual(previousView, targetCamera.worldToCameraMatrix) ||
            !ApproximatelyEqual(previousProjection, targetCamera.projectionMatrix))
        {
            return true;
        }

        int currentCount = cubes == null ? 0 : cubes.Length;
        if (previousModels.Length != currentCount)
        {
            return true;
        }

        for (int i = 0; i < currentCount; i++)
        {
            Matrix4x4 currentModel = cubes[i] == null ? Matrix4x4.identity : cubes[i].localToWorldMatrix;
            if (!ApproximatelyEqual(previousModels[i], currentModel))
            {
                return true;
            }
        }

        return false;
    }

    private void CacheMatrices()
    {
        if (targetCamera == null)
        {
            return;
        }

        previousView = targetCamera.worldToCameraMatrix;
        previousProjection = targetCamera.projectionMatrix;

        int count = cubes == null ? 0 : cubes.Length;
        previousModels = new Matrix4x4[count];

        for (int i = 0; i < count; i++)
        {
            previousModels[i] = cubes[i] == null ? Matrix4x4.identity : cubes[i].localToWorldMatrix;
        }

        hasSnapshot = true;
    }

    private bool ApproximatelyEqual(Matrix4x4 a, Matrix4x4 b)
    {
        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 4; column++)
            {
                if (Mathf.Abs(a[row, column] - b[row, column]) > comparisonEpsilon)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
