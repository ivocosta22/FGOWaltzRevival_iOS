using System;
using UniRx;

namespace Dress.Scenes.Dance.Model
{
	public class PointModel
	{
		private Subject<int> onLevelUppedSubject;

		private Subject<int> onPerfectChangedSubject;

		private bool onlyTotalPerfect;

		public int Tension { get; private set; }

		public int BackTension { get; private set; }

		public int Level { get; private set; }

		public IObservable<int> OnLevelUpped
		{
			get
			{
				return null;
			}
		}

		public int Perfect { get; private set; }

		public int TotalPerfect { get; private set; }

		public IObservable<int> OnPerfectChanged
		{
			get
			{
				return null;
			}
		}

		public int Combo { get; private set; }

		public int MaxCombo { get; private set; }

		public bool AddTension(int add)
		{
			return false;
		}

		public void TensionLevelUp()
		{
		}

		public void ResetTension()
		{
		}

		public bool AddBackTension(int add)
		{
			return false;
		}

		public bool ResetBackTension()
		{
			return false;
		}

		public int GetTensionRatio()
		{
			return 0;
		}

		public static int GetTensionByLevel(int level)
		{
			return 0;
		}

		public static int GetLevelByTension(int tension)
		{
			return 0;
		}

		public void AddPerfect(int num = 1)
		{
		}

		public void SetOnlyTotalPerfect(bool value)
		{
		}

		public void ResetPerfect()
		{
		}

		public void AddCombo(int num = 1)
		{
		}

		public void ResetCombo()
		{
		}
	}
}
