<template>
  <article class="base-card">
    <slot />
  </article>
</template>

<style scoped>
.base-card {
  padding: 24px;
  border: 1px solid rgba(23, 51, 43, 0.1);
  border-radius: 24px;
  background: rgba(255, 255, 255, 0.82);
  box-shadow: 0 18px 48px rgba(23, 51, 43, 0.08);
  backdrop-filter: blur(10px);
}
</style>
