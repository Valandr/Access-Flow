<template>
  <RouterView />
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { RouterView } from 'vue-router'

import { useSession } from '@/stores/session'

const session = useSession()

onMounted(() => {
  void session.initialize()
})
</script>
