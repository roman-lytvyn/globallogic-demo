<template>
  <div>
    <BrandEditor ref="editor" :brand-info="brandInfo"></BrandEditor>
    <v-row class="float-right mt-10 mr-5">
      <v-btn class="mr-4" color="success" @click="updateBrandAsync"
        >Update</v-btn
      >
      <v-btn @click="cancel">Cancel</v-btn>
    </v-row>
  </div>
</template>

<script>
import BrandEditor from "./BrandEditor";
export default {
  name: "BrandEdit",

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
  async mounted() {
    this.brandInfo = await this.$api.Brand.GetBrand(this.$route.params.id);
  },
  methods: {
    cancel() {
      this.$router.push({ name: "brandsList" });
    },
    async updateBrandAsync() {
      if (await this.$refs.editor.validate()) {
        this.loading = true;
        await this.$api.Brand.UpdateBrandAsync(
          this.$route.params.id,
          this.brandInfo
        );
        await this.$router.push({ name: "brandsList" });
      }
    },
  },
};
</script>

<style scoped></style>
