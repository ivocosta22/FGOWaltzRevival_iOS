using Dress.Core.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Dress.Scenes.Dance.Subscriber
{
	internal class TimelineFrameSubscriber : FrameSubscriber
	{
		private GameObject targetObject;

		private Animator animator;

		private PlayableDirector playableDirector;

		public float offsetTime;

		public TimelineFrameSubscriber(FrameProvider provider, GameObject target, TimelineAsset timeline, string streamName)
			: base(null)
		{
		}

		protected override void UpdateFrame(int frame)
		{
		}

		protected override void DisposeImpl()
		{
		}
	}
}
