using System.Text;
using TMPro;
using UnityEngine;

namespace MobilePerformance
{
	public class OptimizedTimerText : MonoBehaviour
	{
		[SerializeField] private TMP_Text timerText;

		private float elapsedTime;
		private StringBuilder stringBuilder = new StringBuilder(32);

		private void Awake()
		{
			if (timerText == null)
			{
				timerText = GetComponent<TMP_Text>();
			}
		}

		private void Update()
		{
			elapsedTime += Time.deltaTime;

			stringBuilder.Clear();
			stringBuilder.Append("Time: ");
			stringBuilder.Append(elapsedTime.ToString("F3"));

			timerText.text = stringBuilder.ToString();
		}
	}
}