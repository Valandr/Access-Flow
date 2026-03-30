<template>
  <button
    class="base-button"
    :data-variant="variant"
    :type="type"
    :disabled="disabled"
  >
    <slot />
  </button>
</template>

<script setup lang="ts">
withDefaults(
  defineProps<{
    type?: 'button' | 'submit' | 'reset'
    variant?: 'primary' | 'secondary' | 'danger'
    disabled?: boolean
  }>(),
  {
    type: 'button',
    variant: 'primary',
    disabled: false
  }
)
</script>

<style scoped>
.base-button {
  border: none;
  border-radius: 999px;
  padding: 12px 18px;
  background: linear-gradient(135deg, #17332b, #2f5d51);
  color: #ffffff;
  cursor: pointer;
  transition:
    transform 160ms ease,
    box-shadow 160ms ease;
  box-shadow: 0 10px 24px rgba(23, 51, 43, 0.16);
}

.base-button[data-variant='secondary'] {
  background: rgba(255, 255, 255, 0.7);
  color: #17332b;
  border: 1px solid rgba(23, 51, 43, 0.14);
  box-shadow: none;
}

.base-button[data-variant='danger'] {
  background: linear-gradient(135deg, #7f1d1d, #b91c1c);
}

.base-button:hover {
  transform: translateY(-1px);
}

.base-button:disabled {
  opacity: 0.5;
  cursor: not-allowed;
  transform: none;
}
</style>
