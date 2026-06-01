using System.Text;
using UnityEngine;

namespace MobilePerformance
{
	public class OptimizedDistanceCubeSpawner : MonoBehaviour
	{
		[SerializeField] private int cubesCount = 50;
		[SerializeField] private float spacing = 2f;
		[SerializeField] private int cubesPerRow = 10;

		[SerializeField] private bool enableLogging = true;
		[SerializeField] private float logInterval = 1f;

		[SerializeField] private GameObject cubePrefab;

		private Transform[] cubeTransforms;
		private string[] cubeNames;
		private StringBuilder logBuilder;
		private float logTimer;

		private void Awake()
		{
			SpawnCubes();
			logBuilder = new StringBuilder(8192);
		}

		private void SpawnCubes()
		{
			cubeTransforms = new Transform[cubesCount];
			cubeNames = new string[cubesCount];

			for (int i = 0; i < cubesCount; i++)
			{
				Vector3 position = GetCubePosition(i);
				GameObject cube = CreateCube(position, i);

				cubeTransforms[i] = cube.transform;
				cubeNames[i] = cube.name;
			}
		}

		private Vector3 GetCubePosition(int index)
		{
			int x = index % cubesPerRow;
			int z = index / cubesPerRow;

			return new Vector3(x * spacing, 0f, z * spacing);
		}

		private GameObject CreateCube(Vector3 position, int index)
		{
			GameObject cube;

			if (cubePrefab != null)
			{
				cube = Instantiate(cubePrefab, position, Quaternion.identity, transform);
			}
			else
			{
				cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
				cube.transform.SetParent(transform);
				cube.transform.position = position;
			}

			cube.name = $"Cube {index + 1}";

			return cube;
		}

		private void Update()
		{
			if (!enableLogging)
			{
				return;
			}

			logTimer += Time.deltaTime;

			if (logTimer >= logInterval)
			{
				logTimer = 0f;
				logBuilder.Clear();

				for (int i = 0; i < cubesCount; i++)
				{
					for (int j = i + 1; j < cubesCount; j++)
					{
						float distance = Vector3.Distance(cubeTransforms[i].position, cubeTransforms[j].position);

						logBuilder.Append(cubeNames[i]);
						logBuilder.Append(" to ");
						logBuilder.Append(cubeNames[j]);
						logBuilder.Append(": ");
						logBuilder.Append(distance.ToString("F2"));
						logBuilder.Append("\n");
					}
				}

				if (logBuilder.Length > 0)
				{
					Debug.LogWarning(logBuilder.ToString());
				}
			}
		}
	}
}