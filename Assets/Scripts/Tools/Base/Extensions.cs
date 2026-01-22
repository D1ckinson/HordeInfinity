using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Assets.Scripts.Tools.Base
{
    public static class Extensions
    {
        private const int Zero = 0;
        private const int One = 1;

        public static bool IsNull<T>(this T argument)
        {
            return argument == null;
        }

        public static bool IsNotNull<T>(this T argument)
        {
            return argument != null;
        }

        public static int ParseOrThrow(this string argument)
        {
            if (int.TryParse(argument, out var result))
            {
                return result;
            }

            throw new ArgumentException();
        }

        public static void SetText(this TMP_Text textWindow, string text)
        {
            textWindow.text = text;
        }

        public static TValue GetValueOrThrow<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key)
        {
            if (dictionary.TryGetValue(key, out TValue value))
            {
                return value;
            }

            throw new KeyNotFoundException();
        }

        public static bool Compare(this Vector2 v1, Vector2 v2, int accuracy)
        {
            bool x = (int)(v1.x * accuracy) == (int)(v2.x * accuracy);
            bool y = (int)(v1.y * accuracy) == (int)(v2.y * accuracy);

            return x && y;
        }

        public static T GetComponentOrThrow<T>(this Component component)
        {
            if (component.TryGetComponent(out T value))
            {
                return value;
            }

            throw new MissingComponentException();
        }

        public static T GetComponentInChildrenOrThrow<T>(this Component component)
        {
            return component.GetComponentInChildren<T>() ?? throw new MissingComponentException();
        }

        public static void ForEach<T>(this IEnumerable<T> collection, Action<T> action)
        {
            foreach (T item in collection)
            {
                action?.Invoke(item);
            }
        }

        public static void ForEachValues<TKey, TValue>(this Dictionary<TKey, TValue> pairs, Action<TValue> action)
        {
            foreach (TValue item in pairs.Values)
            {
                action?.Invoke(item);
            }
        }

        public static void ForEachKeys<TKey, TValue>(this Dictionary<TKey, TValue> pairs, Action<TKey> action)
        {
            foreach (TKey item in pairs.Keys)
            {
                action?.Invoke(item);
            }
        }

        public static string ToWrapText(this IEnumerable<string> strings)
        {
            return string.Join(Environment.NewLine, strings);
        }

        public static void PlayAsNew(this Animator animator, int hash, int layer = 0)
        {
            animator.Play(hash, layer, Zero);
        }

        public static int LastIndex<T>(this ICollection<T> collection)
        {
            return collection.Count - One;
        }

        public static bool Contains(this LayerMask mask, int layer)
        {
            return (mask.value & One << layer) != Zero;
        }

        public static void SetActive(this Component component, bool isActive)
        {
            component.gameObject.SetActive(isActive);
        }

        public static bool IsActive(this Component component)
        {
            return component.gameObject.activeSelf;
        }

        public static void Subscribe(this Button button, UnityAction action)
        {
            button.onClick.AddListener(action);
        }

        public static void SetColor(this Button button, Color color)
        {
            const float HighlightedMultiplier = 1.2f;
            const float PressedMultiplier = 0.8f;
            const float DisabledMultiplier = 0.5f;

            ColorBlock colors = button.colors;

            colors.normalColor = color;
            colors.highlightedColor = color * HighlightedMultiplier;
            colors.pressedColor = color * PressedMultiplier;
            colors.selectedColor = color;
            colors.disabledColor = color * DisabledMultiplier;

            button.colors = colors;
        }

        public static void UnsubscribeAll(this Button button)
        {
            button.onClick.RemoveAllListeners();
        }

        public static void Unsubscribe(this Button button, UnityAction action)
        {
            button.onClick.RemoveListener(action);
        }

        public static int IndexOf<T>(this T[] values, T value)
        {
            return Array.IndexOf(values, value);
        }

        public static string ToMinutesString(this float seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(seconds);

            return $"{(int)time.TotalMinutes}:{time.Seconds:00}";
        }

        public static T Instantiate<T>(this T component, Transform parent, bool worldPositionStays)
            where T : Object
        {
            return Object.Instantiate(component, parent, worldPositionStays);
        }

        public static T Instantiate<T>(this T component, Transform parent)
            where T : Object
        {
            return Object.Instantiate(component, parent);
        }

        public static T Instantiate<T>(this T component, bool isActive = true)
            where T : Component
        {
            T @object = Object.Instantiate(component);
            @object.SetActive(isActive);

            return @object;
        }

        public static T Instantiate<T>(this T component, Vector3 position, Quaternion rotation)
            where T : Component
        {
            return Object.Instantiate(component, position, rotation);
        }

        public static void SetText(this TMP_Text textWindow, int value)
        {
            textWindow.SetText(value.ToString());
        }

        public static int GetStateLayerIndex(this Animator animator, int hash)
        {
            for (int i = Zero; i < animator.layerCount; i++)
            {
                if (animator.HasState(i, hash))
                {
                    return i;
                }
            }

            return -One;
        }

        public static bool IsAnimationFinished(this Animator animator, int hash, int layerIndex = 0)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(layerIndex);
            bool isCurrentState = stateInfo.shortNameHash == hash;

            return isCurrentState == false && (stateInfo.normalizedTime >= One || stateInfo.loop);
        }

        public static void DestroyGameObject(this Component component)
        {
            Object.Destroy(component.gameObject);
        }

        public static void SetShapeRadius(this ParticleSystem system, float radius)
        {
            ParticleSystem.ShapeModule shapeModule = system.shape;
            shapeModule.radius = radius;
        }

        public static void PlayRandomPitch(this AudioSource audioSource, float minPitch = 0.9f, float maxPitch = 1.1f)
        {
            audioSource.pitch = Random.Range(minPitch, maxPitch);
            audioSource.Play();
        }

        public static void SetPosition(this Component component, Transform transform)
        {
            component.transform.position = transform.position;
        }

        public static void SetPosition(this Component component, Vector3 position)
        {
            component.transform.position = position;
        }

        public static bool Approximately(this float value, float second)
        {
            return Mathf.Approximately(value, second);
        }

        public static float Clamp(this float value, float min, float max)
        {
            if (value < min)
            {
                value = min;
            }
            else if (value > max)
            {
                value = max;
            }

            return value;
        }

        public static int Clamp(this int value, int min, int max)
        {
            if (value < min)
            {
                value = min;
            }
            else if (value > max)
            {
                value = max;
            }

            return value;
        }

        public static void PlayIn(this AudioSource source, Vector3 position)
        {
            source.transform.position = position;
            source.Play();
        }

        public static void PlayIn(this ParticleSystem system, Vector3 position)
        {
            system.transform.position = position;
            system.Play();
        }

        public static bool Approximately(this Vector3 vector, Vector3 value)
        {
            return Mathf.Approximately(vector.x, value.x) &&
                Mathf.Approximately(vector.y, value.y) &&
                Mathf.Approximately(vector.z, value.z);
        }

        public static bool ApproximatelyOrLess(this float value, float argument)
        {
            return value.Approximately(argument) || value < argument;
        }

        public static float DistanceTo(this Vector3 from, Vector3 position)
        {
            return (position - from).magnitude;
        }

        public static Vector3 DirectionTo(this Vector3 from, Vector3 position)
        {
            return (position - from).normalized;
        }

        public static Vector3 DirectionTo(this Transform from, Transform target)
        {
            return (target.position - from.position).normalized;
        }

        public static Vector3 DirectionTo<T>(this Transform from, T target)
            where T : MonoBehaviour
        {
            return (target.transform.position - from.position).normalized;
        }

        public static float SqrDistanceTo(this Vector3 position, Transform target)
        {
            return (target.position - position).sqrMagnitude;
        }

        public static float SqrDistanceTo(this Transform transform, Transform target)
        {
            return (target.position - transform.position).sqrMagnitude;
        }

        public static float SqrDistanceTo<T>(this Transform transform, T target)
            where T : MonoBehaviour
        {
            return (target.transform.position - transform.position).sqrMagnitude;
        }

        public static float SqrDistanceTo(this Transform transform, Vector3 position)
        {
            return (position - transform.position).sqrMagnitude;
        }

        public static float DistanceTo(this Transform transform, Transform target)
        {
            return (target.position - transform.position).magnitude;
        }

        public static float DistanceTo(this Transform transform, Vector3 position)
        {
            return (position - transform.position).magnitude;
        }
    }
}
