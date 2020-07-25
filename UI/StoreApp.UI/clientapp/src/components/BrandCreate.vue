<template>
  <div>
    <BrandEditor ref="editor" :brand-info="brandInfo"></BrandEditor>
    <v-row class="float-right mt-10 mr-5">
      <v-btn class="mr-4" color="success" @click="createBrandAsync">Create</v-btn>
      <v-btn @click="cancel">Cancel</v-btn>
    </v-row>
  </div>
</template>

<script>
import BrandEditor from "./BrandEditor";
export default {
  name: "BrandCreate",
  components: {
    BrandEditor,
  },
  data() {
    return {
      brandInfo: {
        name: "",
        quantityHistory: [],
      },
    };
  },
  methods: {
    cancel() {
      this.$router.push({ name: "brandsList" });
    },
    async createBrandAsync() {
      if (await this.$refs.editor.validate()) {
        this.loading = true;
        await this.$api.Brand.CreateBrandAsync(this.brandInfo);
        await this.$router.push({ name: "brandsList" });
      }
    },
  },
};
</script>

<style scoped></style>
