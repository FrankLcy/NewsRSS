<template>
  <div>
    <el-card>
      <template #header>公众号配置管理</template>
      <el-button type="primary" @click="openCreate">新增公众号</el-button>
      <el-table :data="items" style="margin-top: 12px; width: 100%">
        <el-table-column prop="name" label="名称" />
        <el-table-column prop="wechatId" label="微信号" />
        <el-table-column prop="weight" label="权重" width="100" />
        <el-table-column prop="isEnabled" label="启用" width="100" />
      </el-table>
    </el-card>
  </div>
</template>

<script setup>
import { onMounted, ref } from 'vue'
import { getWechatSources } from '../api/wechatSource'

const items = ref([])
const openCreate = () => {}

onMounted(async () => {
  items.value = await getWechatSources()
})
</script>
